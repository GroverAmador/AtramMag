using System;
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

        const int HeroActor = 2;
        const float FlightStart = .14f, ImpactTime = .43f, ReactionTime = .72f;
        enum BattlePose { Idle, Attack, Defend, Heal }
        readonly int[] battleNumbers = new int[3];
        BattlePose battlePose;
        int eventActor, eventTarget, eventElement;
        float eventStart, impactTime;
        bool eventApplied;
        Action eventImpact, eventNext;
        bool ShowingBattleEvent => eventNext != null;
        float EventAge => Time.unscaledTime - eventStart;
        float ImpactAge => EventAge - impactTime;

        void ShowBattleEvent(string text, Action next, BattlePose pose = BattlePose.Idle, int actor = HeroActor,
            int target = HeroActor, int element = 0, Action impact = null)
        {
            message = text;
            eventNext = next;
            eventImpact = impact;
            eventActor = actor;
            eventTarget = target;
            eventElement = element;
            battlePose = pose;
            eventStart = Time.unscaledTime;
            impactTime = pose == BattlePose.Attack ? ImpactTime : .18f;
            eventApplied = false;
            Array.Clear(battleNumbers, 0, battleNumbers.Length);
        }

        void ApplyBattleImpact()
        {
            if (eventApplied) return;
            eventApplied = true;
            eventImpact?.Invoke();
        }

        void AdvanceBattleEvent()
        {
            ApplyBattleImpact();
            Action next = eventNext;
            eventNext = null;
            eventImpact = null;
            next();
        }

        void ReadyForAction() => message = "Elige una acción para esta ronda.";

        bool Boss => room.Template == 19;
        double EscapeChance => .33 / System.Math.Pow(1.5, room.EscapeRound - 1);
        int Glyph => action == 0 ? elements[canvas] : action + 3;
        int CountAlive()
        {
            int alive = 0;
            foreach (Enemy enemy in enemies)
                if (enemy.Health > 0) alive++;
            return alive;
        }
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
            healingChoice = -1;
            inventoryOpen = false;
            defeatParticles?.Clear();
            screen = 3;
            string opening = enemies.Count == 1
                ? $"{enemies[0].Profile.Name} te está estorbando el camino."
                : $"{enemies[0].Profile.Name} y {enemies[1].Profile.Name} te están estorbando el camino.";
            ShowBattleEvent(opening, ReadyForAction);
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
            message = "";
            duration = 9 + (run.Has(14) ? .6f : 0) + (run.Has(15) && room.FirstCanvas ? .3f : 0);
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
            drawing = false;
            if (!valid)
            {
                ShowBattleEvent(feedback, NextCanvas);
                return;
            }

            if (run.Has(18) && deadline + 2 >= Time.unscaledTime + duration) refund = 1;
            if (action == 0)
            {
                int element = Glyph;
                ShowPlayerAttack(targets[canvas], element,
                    Shared ? () => ShowPlayerAttack(targets[1], element, NextCanvas) : NextCanvas, feedback);
            }
            else if (action == 1)
            {
                guard[targets[canvas]] = 5 + run.Level;
                if (Shared) guard[targets[1]] = 5 + run.Level;
                ShowBattleEvent($"{feedback} {run.hero} se protege con un círculo.", NextCanvas, BattlePose.Defend);
            }
            else
            {
                healing += canvasCount == 2 ? (healLimit + 1) / 2 : healLimit;
                room.SilverUsed |= run.Has(13);
                ShowBattleEvent($"{feedback} El círculo aporta poder de curación.", NextCanvas);
            }
        }

        void NextCanvas()
        {
            if (++canvas < canvasCount) { OpenCanvas(); return; }
            run.Refill(refund);
            if (healing > 0)
            {
                ShowBattleEvent($"{run.hero} lanza un hechizo de curación.", ResolvePlayerTurn, BattlePose.Heal,
                    impact: () => HealActor(HeroActor, Mathf.Min(healing, healLimit)));
                return;
            }
            ResolvePlayerTurn();
        }

        void ResolvePlayerTurn()
        {
            if (CountAlive() == 0) Victory();
            else EnemyTurn(0);
        }

        void ShowPlayerAttack(int slot, int element, Action next, string feedback = "")
        {
            string cast = $"{run.hero} lanza {Design.Glyphs[element].ToLowerInvariant()} contra {enemies[slot].Profile.Name}.";
            ShowBattleEvent(string.IsNullOrEmpty(feedback) ? cast : $"{feedback} {cast}",
                next, BattlePose.Attack, HeroActor, slot, element, () => Hit(slot, element));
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
            int blocked = Mathf.Min(damage, enemy.Guard);
            if (blocked > 0) message += $" Su defensa absorbe {blocked}.";
            DamageEnemy(slot, damage - blocked);
            if (enemy.Health == 0 && weak && run.Has(31)) refund = 1;
        }

        void DamageEnemy(int slot, int damage)
        {
            Enemy enemy = enemies[slot];
            int before = enemy.Health;
            enemy.Health = Mathf.Max(0, before - damage);
            int lost = before - enemy.Health;
            if (lost == 0) return;
            battleNumbers[slot] = -lost;
            message += $" {enemy.Profile.Name} pierde {lost} PV.";
            if (enemy.Health == 0)
            {
                enemy.DefeatedAt = Time.unscaledTime;
                EmitDefeatParticles(slot);
                message += " Ha caído.";
                return;
            }
            if (!Boss || run.floor % 10 < 4) return;
            for (int threshold = 3; threshold > 0; threshold--)
            {
                int phase = 1 << threshold;
                if ((enemy.RewardedPhases & phase) != 0 || before * 4 <= enemy.Profile.Health * threshold ||
                    enemy.Health * 4 > enemy.Profile.Health * threshold) continue;
                enemy.RewardedPhases |= phase;
                int inkBefore = run.ink;
                run.Refill(8);
                message += $" Fase del jefe: +{run.ink - inkBefore} de tinta.";
                if (threshold == 1) HealActor(HeroActor, 6);
            }
        }

        void HealActor(int actor, int amount)
        {
            int recovered;
            string name;
            if (actor == HeroActor)
            {
                int before = run.health;
                run.Heal(amount);
                recovered = run.health - before;
                name = run.hero;
            }
            else
            {
                Enemy enemy = enemies[actor];
                recovered = Mathf.Min(amount, enemy.Profile.Health - enemy.Health);
                enemy.Health += recovered;
                name = enemy.Profile.Name;
            }
            if (recovered > 0)
            {
                battleNumbers[actor] = recovered;
                message += $" {name} recupera {recovered} PV.";
            }
            else message += $" {name} ya tiene todos sus PV.";
        }

        void Flee()
        {
            if (MiniBoss) return;
            if (random.NextDouble() < EscapeChance)
            {
                room.EscapeRound++;
                ShowBattleEvent($"{run.hero} logra escapar.", () => BeginBattleTransition(LeaveBattleAfterEscape), impact: () =>
                {
                    if (!run.Has(20) || scapularUsed) return;
                    scapularUsed = true;
                    HealActor(HeroActor, 4);
                });
                return;
            }
            Array.Clear(guard, 0, guard.Length);
            ShowBattleEvent("La huida falló.", () => EnemyTurn(0));
        }

        void UseHealingItem()
        {
            if (!run.Has(Adventure.HealingBread)) return;
            if (run.health >= run.maximum)
            {
                message = "Ya tienes todos tus PV.";
                return;
            }
            healingChoice = -1;
            Array.Clear(guard, 0, guard.Length);
            ShowBattleEvent($"{run.hero} usa un Pan de Cebada.", ResolvePlayerTurn, BattlePose.Heal,
                impact: () =>
                {
                    run.RemoveRelic(Adventure.HealingBread);
                    HealActor(HeroActor, Adventure.BreadHealing);
                });
        }

        void LeaveBattleAfterEscape()
        {
            hero = entry;
            if (Near(Dungeon.Center, 32)) hero = new Vector2(380, 309);
            PlaceEnemies();
            heroWalking = false;
            screen = 2;
            message = "Volviste a la entrada de la sala.";
        }

        void EnemyTurn(int slot)
        {
            if (run.health == 0) { BeginBattleTransition(() => screen = 4); return; }
            if (CountAlive() == 0) { Victory(); return; }
            while (slot < enemies.Count && enemies[slot].Health == 0) slot++;
            if (slot == enemies.Count)
            {
                round++;
                room.EscapeRound++;
                ReadyForAction();
                return;
            }

            int actor = slot;
            Enemy enemy = enemies[actor];
            Action next = () => EnemyTurn(actor + 1);
            int incoming = Intent(enemy);
            enemy.Guard = 0;
            if (Boss && (run.floor == 5 || run.floor == 8 || run.floor == 25))
            {
                bool firstHalf = !enemy.HalfTriggered && enemy.Health * 2 <= enemy.Profile.Health;
                enemy.HalfTriggered |= firstHalf;
                enemy.FollowUp = firstHalf && run.floor != 5;
            }

            string name = enemy.Profile.Name;
            if (incoming == 0)
            {
                ShowBattleEvent($"{name} se prepara.", next);
                return;
            }

            // Las preparaciones y los golpes especiales de los jefes siguen su patrón.
            bool special = Boss && incoming != enemy.Profile.Damage;
            int choice = special ? 100 : random.Next(100);
            int support = Mathf.Max(2, incoming / 2);
            if (choice < 15)
                ShowBattleEvent($"{name} se defiende.", next, BattlePose.Defend, actor,
                    impact: () => enemy.Guard = support);
            else if (choice < 30 && enemy.Health < enemy.Profile.Health)
                ShowBattleEvent($"{name} intenta curarse.", next, BattlePose.Heal, actor,
                    impact: () => HealActor(actor, support));
            else
            {
                string element = Design.Glyphs[enemy.Profile.Element].ToLowerInvariant();
                string strike = special ? $" un golpe especial de {element}" : $" un ataque de {element}";
                ShowBattleEvent($"{name} lanza{strike}.", next, BattlePose.Attack, actor, HeroActor,
                    enemy.Profile.Element, () => EnemyAttack(actor, incoming));
            }
        }

        void EnemyAttack(int slot, int incoming)
        {
            int armored = (incoming * (100 - 5 * Mathf.Min(10, run.Armor)) + 99) / 100;
            int damage = Mathf.Max(0, armored - guard[slot]);
            if (run.Has(26) && !room.ThornUsed && armored > 0 && guard[slot] > 0)
            {
                room.ThornUsed = true;
                message += " El Talismán de Zarzas devuelve daño.";
                DamageEnemy(slot, 3);
            }
            if (damage > 0 && run.Has(19) && !room.HoodUsed)
            {
                room.HoodUsed = true;
                damage = Mathf.Max(0, damage - 2);
            }
            int lost = Mathf.Min(damage, run.health);
            run.health -= lost;
            battleNumbers[HeroActor] = -lost;
            message += lost > 0 ? $" {run.hero} pierde {lost} PV." : $" {run.hero} bloquea el golpe.";
            if (run.health == 0) message += $" {run.hero} ha caído.";
        }

        void Victory()
        {
            int xp = 0;
            foreach (Enemy enemy in enemies) xp += enemy.Profile.XP;
            int before = run.Level;
            run.Gain(xp);
            room.Defeated = true;
            room.Chest |= Boss;
            string result = $"Victoria · +{xp} XP" + (before == run.Level ? "" : $" · Nivel {run.Level}");
            bool chalice = Boss && run.Has(30);
            ShowBattleEvent(chalice ? result + ". Se activa el Cáliz de Estaño." : result, () => BeginBattleTransition(() =>
            {
                screen = 2;
                message = result;
            }), chalice ? BattlePose.Heal : BattlePose.Idle, impact: chalice ? () => HealActor(HeroActor, 8) : null);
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
