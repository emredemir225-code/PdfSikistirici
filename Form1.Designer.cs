using System.Drawing;
using System.Windows.Forms;

namespace PdfKucult
{
    partial class Form1
    {
        private TextBox txtBilgi;
        private Button btnDosyaSec;
        private Button btnKlasorSec;
        private ComboBox cmbSeviye;
        private Button btnSikistir;
        private ProgressBar pbIlerleme;
        private ListBox lstLog;

        private void InitializeComponent()
        {
            this.txtBilgi = new TextBox() 
            { 
                Location = new Point(20, 20), 
                Width = 250, 
                ReadOnly = true, 
                Text = "Dosya/klasör seçin veya sürükleyip bırakın..." 
            };
            this.btnDosyaSec = new Button() { Text = "Dosya Seç", Location = new Point(280, 18), Width = 90 };
            this.btnKlasorSec = new Button() { Text = "Klasör Seç", Location = new Point(380, 18), Width = 90 };
            
            this.cmbSeviye = new ComboBox() { Location = new Point(20, 55), Width = 350, DropDownStyle = ComboBoxStyle.DropDownList };
            this.btnSikistir = new Button() { Text = "Sıkıştır", Location = new Point(380, 53), Width = 90 };
            
            this.pbIlerleme = new ProgressBar() { Location = new Point(20, 90), Width = 450, Height = 23 };
            this.lstLog = new ListBox() { Location = new Point(20, 125), Width = 450, Height = 200 };

            this.btnDosyaSec.Click += new System.EventHandler(this.btnDosyaSec_Click);
            this.btnKlasorSec.Click += new System.EventHandler(this.btnKlasorSec_Click);
            this.btnSikistir.Click += new System.EventHandler(this.btnSikistir_Click);

            this.AllowDrop = true;
            this.DragEnter += new DragEventHandler(this.Form1_DragEnter);
            this.DragDrop += new DragEventHandler(this.Form1_DragDrop);

            this.Text = "PDF Küçült (Tekli / Toplu / Sürükle-Bırak)";
            this.ClientSize = new Size(495, 345);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Controls.AddRange(new Control[] { txtBilgi, btnDosyaSec, btnKlasorSec, cmbSeviye, btnSikistir, pbIlerleme, lstLog });
                        this.Text = "PDF Küçült (Tekli / Toplu / Sürükle-Bırak)";
            this.ClientSize = new Size(495, 345);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath); // <-- Tam buraya ekleyin
            this.Controls.AddRange(new Control[] { txtBilgi, btnDosyaSec, btnKlasorSec, cmbSeviye, btnSikistir, pbIlerleme, lstLog });
        }
    }
}

        }
    }
}
