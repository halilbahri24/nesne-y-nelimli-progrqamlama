using System;
using System.Windows.Forms;

namespace KutuphaneOtomasyon
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            try
            {
                Veritabani.Hazirla();   // DB ve tablolar yoksa olusturulur
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veritabanına bağlanılamadı:\n" + ex.Message);
                return;
            }

            Application.Run(new FrmAna());
        }
    }
}
