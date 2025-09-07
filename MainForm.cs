using System;
using System.Windows.Forms;

namespace RestauranteWinFormsSimple
{
    public class MainForm : Form
    {
        private Button btnCategorias = new Button { Text = "Mantenimiento de Categorías", Width = 240, Height = 35, Top = 20, Left = 30, Font = new System.Drawing.Font("Arial", 10, System.Drawing.FontStyle.Regular) };
        private Button btnPlatillos = new Button { Text = "Mantenimiento de Platillos", Width = 240, Height = 35, Top = 70, Left = 30, Font = new System.Drawing.Font("Arial", 10, System.Drawing.FontStyle.Regular) };
        private Button btnOrdenes = new Button { Text = "Gestión de Órdenes", Width = 240, Height = 35, Top = 120, Left = 30, Font = new System.Drawing.Font("Arial", 10, System.Drawing.FontStyle.Regular) };

        public MainForm()
        {
            Text = "Sistema de Restaurante";
            Width = 320;
            Height = 220;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;

            Controls.Add(btnCategorias);
            Controls.Add(btnPlatillos);
            Controls.Add(btnOrdenes);

            btnCategorias.Click += (s, e) => new CategoriasForm().ShowDialog();
            btnPlatillos.Click += (s, e) => new PlatillosForm().ShowDialog();
            btnOrdenes.Click += (s, e) => new OrdenesForm().ShowDialog();
        }
    }
}
