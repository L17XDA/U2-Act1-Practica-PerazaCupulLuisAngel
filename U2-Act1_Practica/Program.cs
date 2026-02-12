namespace U2_Act1_Practica
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int cantper = 0, edadPer = 0;
            String msgError = "Caracter no valido, ingrese un numero mayor al 0", nomPer = "";
            bool isError = false;


            do
            {
                Console.WriteLine(" -- Ingrese la cantidad de personas que registrará : ");
                try
                {
                    isError = false;
                    cantper = int.Parse(Console.ReadLine());
                    if (cantper <= 0) { isError = true; Console.WriteLine(msgError); }
                } catch (Exception ex) { isError = true; Console.WriteLine(msgError); }
            } while (isError);


            if (cantper == 1)
            {
                do
                {
                    try
                    {
                        isError = false;
                        Console.WriteLine("Ingrese el nombre de la persona :");
                        nomPer = Console.ReadLine();
                        Console.WriteLine("Ingrese la edad de la persona :");
                        edadPer = int.Parse(Console.ReadLine());
                    }
                    catch (Exception ex) { isError = true; Console.WriteLine(msgError); }
                } while (isError);
                if (edadPer >= 18)
                {
                    Console.WriteLine(nomPer + ", usted es mayor de edad al tener la edad de " + edadPer + " años");
                }
                else
                {
                    Console.WriteLine(nomPer + ", usted es menor de edad al tener la edad de " + edadPer + " años");
                }
            } else
            {
                List<String> NomPerMayores = new List<String>();
                List<int> EdadPerMayores = new List<int>();
                List<String> NomPerMenores = new List<String>();
                List<int> EdadPerMenores = new List<int>();
                List<String> NomGen = new List<String>();
                List<int> EdadGen = new List<int>();  

                for (int i = 1; i <= cantper; i++)
                {
                    do
                    {
                        try
                        {
                            isError = false;
                            Console.WriteLine("Ingresa el nombre de la persona:" + i);
                            nomPer = Console.ReadLine();
                            Console.WriteLine("Ingresa el nombre de la edad:" + i);
                            edadPer = int.Parse(Console.ReadLine());
                        }
                        catch (Exception ex) { isError = true; Console.WriteLine(msgError); }
                    } while (isError);

                    NomGen.Add(nomPer);
                    EdadGen.Add(edadPer);
                    if (edadPer >= 18)
                    {
                        NomPerMayores.Add(nomPer);
                        EdadPerMayores.Add(edadPer);
                    }
                    else
                    {
                        NomPerMenores.Add(nomPer);
                        EdadPerMenores.Add(edadPer);
                    }
                }
                Console.WriteLine("");
                Console.WriteLine("Lista General");
                Console.WriteLine("");
                for (int i = 0; i < NomGen.Count; i++)
                {
                    Console.WriteLine(NomGen[i] + " - " + EdadGen[i]);
                }
                Console.WriteLine("");
                Console.WriteLine("-Lista de los Mayores-");
                Console.WriteLine("");
                for (int i = 0; i < NomPerMayores.Count; i++)
                {
                    Console.WriteLine(NomPerMayores[i] + " - " + EdadPerMayores[i]);
                }
                Console.WriteLine("");
                Console.WriteLine("--Lista de los Menores--");
                Console.WriteLine("");
                for (int i = 0; i < NomPerMenores.Count; i++)
                {
                    Console.WriteLine(NomPerMenores[i] + " - " + EdadPerMenores[i]);
                }
            }
        }
    }
}
