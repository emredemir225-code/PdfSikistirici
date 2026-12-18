using PdfKucult;
using Velopack;
using Velopack.Sources;

namespace PdfSikistirici
{
    internal static class Program
    {
        private const string GitHubRepoUrl = "https://github.com/emredemir225-code/PdfSikistirici";


        [STAThread]
        static void Main()
        {
            VelopackApp.Build().Run();

            ApplicationConfiguration.Initialize();

            CheckForUpdatesOnStartup();

            Application.Run(new Form1());
        }

        private static void CheckForUpdatesOnStartup()
        {
            try
            {
                var mgr = new UpdateManager(new GithubSource(GitHubRepoUrl, null, false));
                if (!mgr.IsInstalled)
                    return;

                var newVersion = mgr.CheckForUpdatesAsync().GetAwaiter().GetResult();
                if (newVersion != null)
                {
                    var result = MessageBox.Show(
                        $"Yeni sürüm ({newVersion.TargetFullRelease.Version}) bulundu!\n" +
                        "Güncelleme indirilip uygulama yeniden başlatılsın mı?",
                        "Güncelleme Mevcut - PDF Küçült",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Information);

                    if (result == DialogResult.Yes)
                    {
                        mgr.DownloadUpdatesAsync(newVersion).GetAwaiter().GetResult();
                        mgr.ApplyUpdatesAndRestart(newVersion);
                    }
                }
            }
            catch
            {
                MessageBox.Show(
                    "Güncelleme sunucusuna bağlanamadı. Kontrol Sağlanamadı.",
                    "Güncelleme Kontrolü - PDF Küçült",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }
    }
}
