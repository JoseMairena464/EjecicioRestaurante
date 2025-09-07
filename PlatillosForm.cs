using System;
using System.Linq;
using System.Windows.Forms;

namespace RestauranteWinFormsSimple
{
    public class PlatillosForm : Form
    {
        private DataGridView dgv = new DataGridView { Dock = DockStyle.Top, Height = 220 };
        private Button btnAdd = new Button { Text = "Agregar", Width = 80, Left = 30, Top = 230 };
        private Button btnEdit = new Button { Text = "Editar", Width = 80, Left = 130, Top = 230 };
        private Button btnDelete = new Button { Text = "Eliminar", Width = 80, Left = 230, Top = 230 };

        public PlatillosForm()
        {
            Text = "Mantenimiento de Platillos";
            Width = 500;
            Height = 320;
            Controls.Add(dgv);
            Controls.Add(btnAdd);
            Controls.Add(btnEdit);
            Controls.Add(btnDelete);

            LoadGrid();

            btnAdd.Click += (s, e) =>
            {
                if (!DataStore.Categorias.Any())
                {
                    MessageBox.Show("Primero agregue categorías.");
                    return;
                }
                string nombre = Prompt("Nombre del platillo:");
                string catNombre = Prompt("Categoría:");
                var cat = DataStore.Categorias.FirstOrDefault(c => c.Nombre == catNombre);
                if (cat == null) { MessageBox.Show("Categoría no encontrada."); return; }
                if (decimal.TryParse(Prompt("Precio:"), out decimal precio) && precio > 0)
                {
                    DataStore.Platillos.Add(new Platillo { Nombre = nombre, Categoria = cat, Precio = precio });
                    LoadGrid();
                }
            };

            btnEdit.Click += (s, e) =>
            {
                if (dgv.CurrentRow?.DataBoundItem is Platillo p)
                {
                    string nombre = Prompt("Nuevo nombre:", p.Nombre);
                    string catNombre = Prompt("Nueva categoría:", p.Categoria.Nombre);
                    var cat = DataStore.Categorias.FirstOrDefault(c => c.Nombre == catNombre);
                    if (cat == null) return;
                    if (decimal.TryParse(Prompt("Nuevo precio:", p.Precio.ToString()), out decimal precio) && precio > 0)
                    {
                        p.Nombre = nombre;
                        p.Categoria = cat;
                        p.Precio = precio;
                        LoadGrid();
                    }
                }
            };

            btnDelete.Click += (s, e) =>
            {
                if (dgv.CurrentRow?.DataBoundItem is Platillo p)
                {
                    if (MessageBox.Show("¿Eliminar este platillo?", "Confirmar", MessageBoxButtons.YesNo) == DialogResult.Yes)
                    {
                        DataStore.Platillos.Remove(p);
                        LoadGrid();
                    }
                }
            };
        }

        private void LoadGrid()
        {
            dgv.DataSource = null;
            dgv.DataSource = DataStore.Platillos.Select(p => new { p.Nombre, Categoria = p.Categoria.Nombre, p.Precio }).ToList();
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private string Prompt(string text, string value = "")
        {
            return Microsoft.VisualBasic.Interaction.InputBox(text, "Entrada", value);
        }
    }
}

