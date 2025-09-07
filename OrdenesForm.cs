using System;
using System.Linq;
using System.Windows.Forms;

namespace RestauranteWinFormsSimple
{
    public class OrdenesForm : Form
    {
        private Label lblCategoria = new Label { Text = "Seleccione Categoría:", Left = 20, Top = 10, Width = 150 };
        private ComboBox cbCategorias = new ComboBox { Left = 20, Top = 30, Width = 220 };
        private Label lblPlatillos = new Label { Text = "Platillos disponibles:", Left = 20, Top = 60, Width = 150 };
        private ListBox lbPlatillos = new ListBox { Left = 20, Top = 80, Width = 220, Height = 150 };
        private DataGridView dgv = new DataGridView { Left = 260, Top = 30, Width = 430, Height = 200 };
        private Label lblTotal = new Label { Left = 260, Top = 240, Width = 200, Font = new System.Drawing.Font("Arial", 10, System.Drawing.FontStyle.Bold) };

        private Orden orden = new Orden();

        public OrdenesForm()
        {
            Text = "Gestión de Órdenes";
            Width = 720;
            Height = 320;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;

            Controls.Add(lblCategoria);
            Controls.Add(cbCategorias);
            Controls.Add(lblPlatillos);
            Controls.Add(lbPlatillos);
            Controls.Add(dgv);
            Controls.Add(lblTotal);

            cbCategorias.DataSource = DataStore.Categorias.ToList();
            cbCategorias.SelectedIndexChanged += (s, e) =>
            {
                if (cbCategorias.SelectedItem is Categoria cat)
                {
                    lbPlatillos.DataSource = DataStore.Platillos.Where(p => p.Categoria == cat).ToList();
                    lbPlatillos.DisplayMember = "Nombre";
                }
            };

            lbPlatillos.DoubleClick += (s, e) =>
            {
                if (lbPlatillos.SelectedItem is Platillo p)
                {
                    var detalle = orden.Detalles.FirstOrDefault(d => d.Platillo == p);
                    if (detalle == null)
                        orden.Detalles.Add(new DetalleOrden { Platillo = p, Cantidad = 1 });
                    else
                        detalle.Cantidad++;

                    LoadGrid();
                }
            };

            dgv.CellDoubleClick += (s, e) =>
            {
                if (e.RowIndex >= 0)
                {
                    var platNombre = dgv.Rows[e.RowIndex].Cells[0].Value.ToString();
                    var detalle = orden.Detalles.FirstOrDefault(d => d.Platillo.Nombre == platNombre);
                    if (detalle != null)
                    {
                        if (MessageBox.Show("Eliminar este platillo de la orden?", "Confirmar", MessageBoxButtons.YesNo) == DialogResult.Yes)
                        {
                            orden.Detalles.Remove(detalle);
                            LoadGrid();
                        }
                    }
                }
            };

            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            LoadGrid();
        }

        private void LoadGrid()
        {
            dgv.DataSource = null;
            dgv.DataSource = orden.Detalles.Select(d => new
            {
                Platillo = d.Platillo.Nombre,
                d.Cantidad,
                Precio = d.Platillo.Precio,
                d.Subtotal
            }).ToList();

            lblTotal.Text = $"Total de la orden: {orden.Total:C}";
        }
    }
}

