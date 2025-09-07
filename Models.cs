using System;
using System.Collections.Generic;
using System.Linq;

namespace RestauranteWinFormsSimple
{
    public class Categoria
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Nombre { get; set; } = "";
        public override string ToString() => Nombre;
    }

    public class Platillo
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Nombre { get; set; } = "";
        public Categoria Categoria { get; set; }
        public decimal Precio { get; set; }
    }

    public class DetalleOrden
    {
        public Platillo Platillo { get; set; }
        public int Cantidad { get; set; }
        public decimal Subtotal => (Platillo?.Precio ?? 0) * Cantidad;
    }

    public class Orden
    {
        public List<DetalleOrden> Detalles { get; set; } = new List<DetalleOrden>();
        public decimal Total => Detalles.Sum(d => d.Subtotal);
    }

    public static class DataStore
    {
        public static List<Categoria> Categorias = new List<Categoria>()
        {
            new Categoria { Nombre = "Entradas" },
            new Categoria { Nombre = "Principales" },
            new Categoria { Nombre = "Postres" },
            new Categoria { Nombre = "Bebidas" }
        };

        public static List<Platillo> Platillos = new List<Platillo>()
        {
            new Platillo { Nombre = "Ensalada César", Categoria = Categorias[0], Precio = 4.5m },
            new Platillo { Nombre = "Pollo Asado", Categoria = Categorias[1], Precio = 8.75m },
            new Platillo { Nombre = "Flan", Categoria = Categorias[2], Precio = 3.0m },
            new Platillo { Nombre = "Limonada", Categoria = Categorias[3], Precio = 1.75m }
        };
    }
}
