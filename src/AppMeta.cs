namespace VgnX68Hub {
    // Tek Doğru Kaynak (Single Source of Truth):
    // Sürüm, ekran sayısı veya canlı RGB modu sayısı değiştiğinde SADECE bu dosyayı güncellemek yeterlidir!
    // Uygulama, Kurulum (Setup), Registry DisplayVersion, AssemblyVersion/FileVersion ve tüm metinler buradan okunur.
    public static class AppMeta {
        public const string Version       = "5.1.0";
        public const string AssemblyVer   = "5.1.0.0";
        public const string ShortVersion  = "v5.1";
        public const int CategoryCount    = 18;
        public const int PerCategory      = 15;
        public const int ScreenTotal      = CategoryCount * PerCategory; // 270
        public const int LiveRgbCount     = 50;
        public const string AppName       = "VGN X68 Hub";
        public const string FullTitle     = AppName + " " + ShortVersion;
        public const string Author        = "Selçuk Enes Emik";
        public const string AuthorAscii   = "Selcuk Enes Emik";
        public const string RepoUrl       = "https://github.com/selcukenes0/vgn-x68-hub";
    }
}
