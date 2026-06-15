using System;

class Program
{
    static void Main(string[] args)
    {
        // Array que almacena los productos disponibles
        string[] productos =
        {
            "Gallo Pinto",
            "Casado",
            "Empanada de Queso",
            "Cafe Negro",
            "Cafe con Leche",
            "Refresco Natural",
            "Sandwich de Jamon",
            "Queque de Chocolate"
        };

        // Arreglo con los precios correspondientes a cada producto 
        double[] precios =
        {
            2500,
            4200,
            1200,
            1000,
            1300,
            1500,
            2200,
            1800
        };

        /*
            Matriz de ventas

            Columna 0 -> Índice del producto
            Columna 1 -> Cantidad
            Columna 2 -> Estado
            0 = Cancelado
            1 = Activo
            2 = Finalizado
        */
        int[,] ventas = new int[100, 3];

        // Lleva el control de las ventas
        int cantidadVentas = 0;

        // Guarda la opción seleccionada en el menú
        int opcion = 0;

        do
        {
            Console.Clear();

            Console.WriteLine("----------------");
            Console.WriteLine("Soda Solidarista");
            Console.WriteLine("----------------");
            Console.WriteLine("1. Ver catalogo");
            Console.WriteLine("2. Registrar venta");
            Console.WriteLine("3. Mostrar ventas");
            Console.WriteLine("4. Mostrar total vendido");
            Console.WriteLine("5. Salir");
            Console.WriteLine();

            Console.Write("Seleccione una opcion: ");

            // Valida que la opción ingresada sea valida
            while (!int.TryParse(Console.ReadLine(), out opcion) || opcion < 1 || opcion > 5)
            {
                Console.Write("Opcion invalida. Ingrese una opcion del 1 al 5: ");
            }

            switch (opcion)
            {
                case 1:
                    MostrarCatalogo(productos, precios);
                    break;

                case 2:
                    RegistrarVenta(productos, precios, ventas, ref cantidadVentas);
                    break;

                case 3:
                    MostrarVentas(productos, precios, ventas, cantidadVentas);
                    break;

                case 4:
                    MostrarTotal(precios, ventas, cantidadVentas);
                    break;

                case 5:
                    Console.WriteLine();
                    Console.WriteLine("Gracias por utilizar el sistema.");
                    break;
            }

        } while (opcion != 5);
    }

    // Muestra el catálogo disponible
    static void MostrarCatalogo(string[] productos, double[] precios)
    {
        Console.Clear();

        Console.WriteLine("----Catalogo----");
        Console.WriteLine();

        // Recorre todos los productos disponibles 
        for (int i = 0; i < productos.Length; i++)
        {
            Console.WriteLine((i + 1) + ". " + productos[i] + " " + precios[i] + " colones" );
        }

        Console.WriteLine();
        Console.WriteLine("Presione una tecla para continuar...");
        Console.ReadKey();
    }

    // Registra las nuevas ventas en la matriz 
    static void RegistrarVenta(string[] productos, double[] precios, int[,] ventas, ref int cantidadVentas)
    {
        Console.Clear();

        // Verifica que aún exista espacio en la matriz
        if (cantidadVentas >= ventas.GetLength(0))
        {
            Console.WriteLine("No hay espacio para registrar mas ventas.");
            Console.ReadKey();
            return;
        }

        Console.WriteLine("----Registar venta----");
        Console.WriteLine();

        // Muestra el catálogo para poder seleccionar 
        for (int i = 0; i < productos.Length; i++)
        {
            Console.WriteLine((i + 1) + ". " + productos[i] + " " + precios[i] + " colones" );
        }

        int producto;

        Console.WriteLine();
        Console.Write("Seleccione el producto: ");

        // Valida que el producto exista
        while (!int.TryParse(Console.ReadLine(), out producto) ||
               producto < 1 ||
               producto > productos.Length)
        {
            Console.Write("Producto invalido. Intente nuevamente: ");
        }

        // Convierte el número mostrado en índice del array
        producto--;

        int cantidad;

        Console.Write("Ingrese la cantidad: ");

        // Acepta cantidades positivas sino rechaza
        while (!int.TryParse(Console.ReadLine(), out cantidad) ||
               cantidad <= 0)
        {
            Console.Write("Cantidad invalida. Intente nuevamente: ");
        }

        int estado;

        Console.WriteLine();
        Console.WriteLine("Estado de la venta");
        Console.WriteLine("0 = Cancelado");
        Console.WriteLine("1 = Activo");
        Console.WriteLine("2 = Finalizado");
        Console.Write("Seleccione el estado: ");

        // Valida que el estado sea permitido 
        while (!int.TryParse(Console.ReadLine(), out estado) ||
               estado < 0 ||
               estado > 2)
        {
            Console.Write("Estado invalido. Ingrese 0, 1 o 2: ");
        }

        // Guarda la información en la matriz
        ventas[cantidadVentas, 0] = producto;
        ventas[cantidadVentas, 1] = cantidad;
        ventas[cantidadVentas, 2] = estado;

        cantidadVentas++;

        Console.WriteLine();
        Console.WriteLine("Venta registrada correctamente.");
        Console.WriteLine("Presione una tecla para continuar...");
        Console.ReadKey();
    }

    // Muestra todas las ventas que se almacenaron 
    static void MostrarVentas(string[] productos, double[] precios, int[,] ventas, int cantidadVentas)
    {
        Console.Clear();

        Console.WriteLine("----Historial de ventas----");
        Console.WriteLine();

        if (cantidadVentas == 0)
        {
            Console.WriteLine("No existen ventas registradas.");
        }
        else
        {
            // Recorre todas las ventas registradas 
            for (int i = 0; i < cantidadVentas; i++)
            {
                int indice = ventas[i, 0];
                int cantidad = ventas[i, 1];
                int estado = ventas[i, 2];

                // Calcula el total por precio y cantidad 
                double total = cantidad * precios[indice];

                Console.WriteLine("--------------------------------------");
                Console.WriteLine("Venta #" + (i + 1));
                Console.WriteLine("Producto : " + productos[indice]);
                Console.WriteLine("Cantidad : " + cantidad);
                Console.WriteLine("Precio   : " + precios[indice] + " colones" );
                Console.WriteLine("Total    : " + total + " colones" );

                // verifica como se guarda la venta 
                if (estado == 0)
                    Console.WriteLine("Estado   : Cancelado");
                else if (estado == 1)
                    Console.WriteLine("Estado   : Activo");
                else
                    Console.WriteLine("Estado   : Finalizado");
            }
        }

        Console.WriteLine();
        Console.WriteLine("Presione una tecla para continuar...");
        Console.ReadKey();
    }

    // Calcula el monto total que se ha vendido 
    static void MostrarTotal(double[] precios, int[,] ventas, int cantidadVentas)
    {
        Console.Clear();

        double totalGeneral = 0;

        // Suma las ventas activas y finalizadas (canceladas no)
        for (int i = 0; i < cantidadVentas; i++)
        {
            if (ventas[i, 2] == 1 || ventas[i, 2] == 2)
            {
                int indice = ventas[i, 0];
                int cantidad = ventas[i, 1];

                totalGeneral += cantidad * precios[indice];
            }
        }

        Console.WriteLine("----Total vendido----");
        Console.WriteLine();
        Console.WriteLine("Monto total: " + totalGeneral + " colones" );

        Console.WriteLine();
        Console.WriteLine("Presione una tecla para continuar...");
        Console.ReadKey();
    }
}