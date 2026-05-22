//Clase inicial
Console.WriteLine("Bienvenidos");

//AGREGAR LIGA 3
Liga3 myLiga3 = new Liga3();

myLiga3.Mostrar();
//myLiga3.MostrarResultado();
Console.ReadKey();

//AGREGAR LA CLASE ORGANIZAR
Organizar liga3org = new Organizar();

//asignando las victorias 
liga3org.win[0] = myLiga3.R; liga3org.win[1] = myLiga3.S; liga3org.win[2] = myLiga3.T; liga3org.win[3] = myLiga3.U; liga3org.win[4] = myLiga3.V;

//asignando las carreras 
liga3org.care[0] = myLiga3.CaR; liga3org.care[1] = myLiga3.CaS; liga3org.care[2] = myLiga3.CaT; liga3org.care[3] = myLiga3.CaU; liga3org.care[4] = myLiga3.CaV;

//Ordegar los equipos
liga3org.Ordenar();

//AQUI MUESTRA LOS RESULTADOS DE LA ENTRADA Y ORGANIZACION DE DATOS
liga3org.Mostrar();
Console.ReadKey();

//AQUI MUESTRA LOS CLASIFICADOS
liga3org.Nombrar();
liga3org.Clasificado();
Console.ReadKey();

//crear una clase para losPlayoffs
Playoffs losPlayoffs = new Playoffs();

//asignando los Clasificados 
for (int cont = 0; cont <= 2; cont++) { losPlayoffs.Clasificados[cont] = liga3org.equipo[cont]; }

//AQUI MUESTRA LOS Playoffs
losPlayoffs.Mostrar();
