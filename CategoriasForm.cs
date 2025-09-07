using System;
using System.Linq;
using System.Windows.Forms;

namespace RestauranteWinFormsSimple
{
    public class CategoriasForm : Form
    {
        private DataGridView dgv = new DataGridView { Dock = DockStyle.Top, Height = 220 };
        private Button btnAdd = new Button { Text = "Agregar", Width = 100, Left = 30, Top = 230, Font = new System.Drawing.Font("Arial", 9) };
        private Button btnEdit = new Button { Text = "Editar", Width = 100, Left = 140, Top = 230, Font = new System.Drawing.Font("Arial", 9) };
        private Button btnDelete = new Button { Text = "Eliminar", Width = 100, Left = 250, Top = 230, Font = new System.Drawing.Font("Arial", 9) };

        public CategoriasForm()
        {
            Text = "Mantenimiento de Categorías";
            Width = 400;
            Height = 320;
            Controls.Add(dgv);
            Controls.Add(btnAdd);
            Controls.Add(btnEdit);
            Controls.Add(btnDelete);

            LoadGrid();

            btnAdd.Click += (s, e) =>
            {
                string nombre = Prompt("Ingrese el nombre de la categoría:");
                if (!string.IsNullOrWhiteSpace(nombre))
                {
                    DataStore.Categorias.Add(new Categoria { Nombre = nombre });
                    LoadGrid();
                }
            };

            btnEdit.Click += (s, e) =>
            {
                if (dgv.CurrentRow?.DataBoundItem is Categoria cat)
                {
                    string nombre = Prompt("Nuevo nombre:", cat.Nombre);
                    if (!string.IsNullOrWhiteSpace(nombre))
                    {
                        cat.Nombre = nombre;
                        LoadGrid();
                    }
                }
            };

            btnDelete.Click += (s, e) =>
            {
                if (dgv.CurrentRow?.DataBoundItem is Categoria cat)
                {
                    if (MessageBox.Show("¿Eliminar esta categoría?", "Confirmar", MessageBoxButtons.YesNo) == DialogResult.Yes)
                    {
                        DataStore.Categorias.Remove(cat);
                        DataStore.Platillos.RemoveAll(p => p.Categoria == cat);
                        LoadGrid();
                    }
                }
            };
        }

        private void LoadGrid()
        {
            dgv.DataSource = null;
            dgv.DataSource = DataStore.Categorias.ToList();
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private string Prompt(string text, string value = "")
        {
            return Microsoft.VisualBasic.Interaction.InputBox(text, "Entrada", value);
        }
    }
}

