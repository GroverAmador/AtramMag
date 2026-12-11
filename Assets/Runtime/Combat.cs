using System.Collections.Generic;
using UnityEngine;

namespace AtramMag
{
    public sealed partial class AtramGame
    {
        readonly List<Enemy> enemies = new();
        readonly List<int> targets = new();
        readonly List<List<Vector2>> strokes = new();
        readonly int[] elements = { 0, 0 };
        readonly int[] guard = new int[2];
        int round, action, canvas, canvasCount, healing, healLimit, refund;
        float deadline, duration;
        bool drawing, penDown;
        AudioSource speaker;
        AudioClip[] tones;

        bool Boss => room.Template == 19;
        double EscapeChance => .33 / System.Math.Pow(1.5, room.EscapeRound - 1);
        int Glyph => action == 0 ? elements[canvas] : action + 3;
        int CountAlive() => enemies.FindAll(enemy => enemy.Health > 0).Count;
        bool Shared => canvasCount == 1 && targets.Count == 2;
        int Cost(int count) => count * 4 - (room.FirstCanvas && run.Has(17) ? 1 : 0);

        void OpenBattle()
        {
            if (lastEncounter != room)
            {
                room.FirstCanvas = true;
                room.SilverUsed = room.HoodUsed = room.ThornUsed = room.SharpenUsed = false;
                lastEncounter = room;
            }
            enemies.Clear();
            foreach (var profile in room.Enemies) enemies.Add(new Enemy(profile));
            round = 1;
            battleAction = 0;
            elementSlot = -1;
            screen = 3;
            message = "Elige una acción para esta ronda.";
        }

        void StartAction(int choice)
        {
            targets.Clear();
            for (int i = 0; i < enemies.Count; i++)
                if (enemies[i].Health > 0) targets.Add(i);
            canvasCount = run.Has(1) ? 1 : targets.Count;
            int cost = Cost(canvasCount);
            if (run.ink < cost) { message = "No tienes tinta para esta acción."; return; }
            run.ink -= cost;
            action = choice;
            canvas = healing = refund = 0;
            healLimit = 10 + 2 * (run.Level - 1) + (run.Has(12) ? 2 : 0);
            if (action == 2 && run.Has(13) && !room.SilverUsed) healLimit += 3;
            System.Array.Clear(guard, 0, guard.Length);
            OpenCanvas();
        }

        void OpenCanvas()
        {
            strokes.Clear();
            penDown = false;
            drawingFinger = -1;
            drawing = true;
            duration = 7 + (run.Has(14) ? .6f : 0) + (run.Has(15) && room.FirstCanvas ? .3f : 0);
            deadline = Time.unscaledTime + duration;
            room.FirstCanvas = false;
        }

        void UseSeal()
        {
            if (run.charges <= 0 || run.seal != Glyph) return;
            run.charges--;
            FinishCanvas(true, "Sello de Cera Arcana.", 0);
        }

        void FinishCanvas(bool valid, string feedback, int tone)
        {
            speaker.PlayOneShot(tones[tone], .35f);
            message = feedback;
            if (valid)
            {
                if (run.Has(18) && deadline + 2 >= Time.unscaledTime + duration) refund = 1;
                if (action == 0)
                {
                    Hit(targets[canvas], Glyph);
                    if (Shared) Hit(targets[1], Glyph);
                }
                else if (action == 1)
                {
                    guard[targets[canvas]] = 5 + run.Level;
                    if (Shared) guard[targets[1]] = 5 + run.Level;
                }
                else
                {
                    healing += canvasCount == 2 ? (healLimit + 1) / 2 : healLimit;
                    room.SilverUsed |= run.Has(13);
                }
            }

            if (++canvas < canvasCount) { OpenCanvas(); return; }
            drawing = false;
            run.Refill(refund);
            run.Heal(Mathf.Min(healing, healLimit));
            if (CountAlive() == 0) Victory();
            else EnemyTurn();
        }

        void Hit(int slot, int element)
        {
            Enemy enemy = enemies[slot];
            int bonus = run.Has(8 + (element == 2 ? 3 : element == 3 ? 2 : element)) ? 2 : 0;
            if (run.Has(27) && !room.SharpenUsed) { bonus += 2; room.SharpenUsed = true; }
            if (Boss && round == 1 && run.Has(32)) bonus += 3;
            int damage = 12 + 2 * (run.Level - 1) + Mathf.Min(6, bonus);
            bool weak = element == (enemy.Profile.Element + 1) % 4;
            if (weak) damage = damage * 3 / 2;
            DamageEnemy(enemy, damage);
            if (enemy.Health == 0 && weak && run.Has(31)) refund = 1;
        }

        void DamageEnemy(Enemy enemy, int damage)
        {
            int before = enemy.Health;
            enemy.Health = Mathf.Max(0, before - damage);
            if (!Boss || run.floor % 10 < 4 || enemy.Health == 0) return;
            for (int threshold = 3; threshold > 0; threshold--)
                if (before * 4 > enemy.Profile.Health * threshold && enemy.Health * 4 <= enemy.Profile.Health * threshold)
                {
                    run.Refill(8);
                    if (threshold == 1) run.Heal(6);
                    message += " · Fase del jefe: +8 tinta";
                }
        }

        void Flee()
        {
            if (random.NextDouble() < EscapeChance)
            {
                room.EscapeRound++;
                if (run.Has(20) && !scapularUsed) { scapularUsed = true; run.Heal(4); }
                hero = entry;
                if (Near(Dungeon.Center, 32)) hero = new Vector2(380, 309);
                PlaceEnemies();
                heroWalking = false;
                screen = 2;
                message = "Volviste a la entrada de la sala.";
                return;
            }
            message = "La huida falló.";
            System.Array.Clear(guard, 0, guard.Length);
            EnemyTurn();
        }

        void EnemyTurn()
        {
            int received = 0;
            for (int i = 0; i < enemies.Count; i++)
            {
                Enemy enemy = enemies[i];
                if (enemy.Health == 0) continue;
                int incoming = Intent(enemy);
                if (Boss && (run.floor == 5 || run.floor == 8 || run.floor == 25))
                {
                    bool firstHalf = !enemy.HalfTriggered && enemy.Health * 2 <= enemy.Profile.Health;
                    enemy.HalfTriggered |= firstHalf;
                    enemy.FollowUp = firstHalf && run.floor != 5;
                }
                int armored = (incoming * (100 - 5 * Mathf.Min(10, run.Armor)) + 99) / 100;
                int damage = Mathf.Max(0, armored - guard[i]);
                if (run.Has(26) && !room.ThornUsed && armored > 0 && guard[i] > 0)
                {
                    room.ThornUsed = true;
                    DamageEnemy(enemy, 3);
                }
                if (damage > 0 && run.Has(19) && !room.HoodUsed)
                {
                    room.HoodUsed = true;
                    damage = Mathf.Max(0, damage - 2);
                }
                received += damage;
                run.health = Mathf.Max(0, run.health - damage);
                if (run.health == 0) { screen = 4; return; }
            }
            if (received > 0) { hurtAnimation = Time.unscaledTime + .35f; message += " · -" + received + " PV"; }
            if (CountAlive() == 0) { Victory(); return; }
            round++;
            room.EscapeRound++;
        }

        void Victory()
        {
            int xp = 0;
            foreach (Enemy enemy in enemies) xp += enemy.Profile.XP;
            int before = run.Level;
            run.Gain(xp);
            room.Defeated = true;
            room.Chest |= Boss;
            if (Boss && run.Has(30)) run.Heal(8);
            screen = 2;
            message = "Victoria · +" + xp + " XP" + (before == run.Level ? "" : " · Nivel " + run.Level);
        }

        int Intent(Enemy enemy)
        {
            int damage = enemy.Profile.Damage;
            if (!Boss) return enemies.Count == 2 ? (damage * 3 + 3) / 4 : damage;
            bool half = enemy.Health * 2 <= enemy.Profile.Health;
            int triple = round % 3;
            int quad = round % 4;
            int modifier = run.floor switch
            {
                0 => triple == 0 ? 2 : 0,
                1 => round == 1 ? -damage : 0,
                2 => round % 2 == 0 ? -2 : 0,
                3 or 12 => round == 1 ? -damage : round == 2 ? 3 : 0,
                4 or 21 => triple == 0 ? -damage : triple == 1 && round > 1 ? 4 : 0,
                5 => half && !enemy.HalfTriggered ? -damage : 0,
                6 => round == 1 ? -3 : round == 2 ? 2 : 0,
                7 => round % 2 == 0 ? 2 : 0,
                8 or 25 => half && !enemy.HalfTriggered ? -damage : enemy.FollowUp ? 4 : 0,
                9 or 14 => triple == 2 ? -damage : triple == 0 ? 5 : 0,
                10 => triple == 0 ? 2 : 0,
                11 => round == 1 ? -3 : 0,
                13 => round == 3 ? 3 : 0,
                15 => round % 2 == 1 ? -2 : 0,
                16 or 22 => half ? 2 : 0,
                17 => round == 3 ? -damage : round == 4 ? 4 : 0,
                18 => round % 2 == 1 ? -2 : 2,
                19 or 29 => quad == 2 ? -3 : quad == 3 ? -damage : quad == 0 ? (run.floor == 19 ? 6 : half ? 8 : 7) : 0,
                20 => round == 1 ? -4 : 0,
                23 => round % 2 == 0 ? -3 : 0,
                24 => triple == 2 ? -damage : triple == 0 ? 6 : 0,
                26 => round % 2 == 0 ? 3 : 0,
                27 => triple == 1 ? -2 : triple == 0 ? 3 : 0,
                28 => round == 1 ? 3 : round == 2 ? -3 : 0,
                _ => 0
            };
            return damage + modifier;
        }

        static AudioClip Tone(int frequency)
        {
            var samples = new float[5600];
            for (int i = 0; i < samples.Length; i++)
                samples[i] = Mathf.Sin(i * frequency * 2 * Mathf.PI / 44100) * (1 - (float)i / samples.Length) * .3f;
            AudioClip clip = AudioClip.Create("Trazo " + frequency, samples.Length, 1, 44100, false);
            clip.SetData(samples, 0);
            return clip;
        }
    }
}
