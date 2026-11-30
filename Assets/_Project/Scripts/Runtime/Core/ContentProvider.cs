namespace AtramMag
{
    /// <summary>
    /// Decide qué contenido carga el núcleo cuando una escena se abre directamente sin base de datos asignada:
    /// escenas A1_* → contenido del Acto 1 (Act1Content + guion JSON); resto → contenido de prueba del prototipo.
    /// Solo se usa la primera vez (GameCore persiste entre escenas).
    /// </summary>
    public static class ContentProvider
    {
        /// <summary>Base de datos de la campaña completa (actos 1-4).</summary>
        public static GameDatabase Campaign() => Act4Content.Build();

        public static GameDatabase ForScene(string sceneName)
        {
            // Una sola base de datos para toda la campaña: las banderas y objetos pasan de un acto al siguiente.
            if (!string.IsNullOrEmpty(sceneName) && (sceneName.StartsWith("A1_") || sceneName.StartsWith("A2_") || sceneName.StartsWith("A3_") || sceneName.StartsWith("A4_"))) return Act4Content.Build();
            return null; // GameCore usa PlaceholderContent
        }
    }
}
