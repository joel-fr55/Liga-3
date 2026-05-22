//clase Playoffs
public class Playoffs{
    public String[] Clasificados = new string[3];                                       //variables para los nombres de los team
    public String[] Ganador = new string[2];                                            //variables para definir los ganadores
    public int V, H;                                                                    //variables para contar las victorias y derrotas
    public int WinV, WinH;                                                              //variables para contar las victorias y derrotas V/H
    public String Visit = " ", Home = " ";                                              //variables de los nombre de equipos HOME Y VISIT de c/a game

    public void LosPlayoffs(){                                                         //metodo para Mostrar los Playoffs
        Console.WriteLine("\n\n********************************* THE PLAYOFF ***********************************");
        Console.WriteLine("{0}\t\t{1}", "(1 Clasification)", Clasificados[0]);
        Console.WriteLine("{0}{1}{2}{3}{4}\t\t", "WILDCARD\t\t(", Clasificados[1], ") - (", Clasificados[2], ")");
        
    }//fin del metodo LosPlayoffs

    public void Contar(){                                                         //metodo para contar las carreras
        Random numerosAleatorios = new Random();
        { do { V = numerosAleatorios.Next(0, 10); H = numerosAleatorios.Next(0, 10); } while (V == H); }     
            
    }//fin del metodo Contar

    public void Reiniciar() { WinV = 0; WinH = 0; }                               //metodo para Reiniciar las victorias y derrotas

    public void Versus(String team1, String team2){                               //metodo para Mostrar los Versus de c/a partido
        Visit = team1; Home = team2;
        Contar();
        Console.WriteLine(Visit + ":" + V + " VS " + Home + ":" + H);
    }

    public void WILDCARD() {                                                          //metodo para Jugar los clasificados 2 y 3
        Console.WriteLine("\n*********************** WILDCARD ***************************");
        Console.WriteLine("\t\t     {0} {1} {2}\n", Clasificados[1], "-",  Clasificados[2]);
        Console.ReadKey();
        do { Versus(Clasificados[1], Clasificados[2]);
            if (V >= H) { WinV++; } if (H >= V) { WinH++; }
            Console.ReadKey();
        } while (WinV <= 0 && WinH <= 0);
        if (WinV >= WinH) { Ganador[0] = Visit; } else { Ganador[0] = Home; }
        Console.WriteLine("Winner: " + Ganador[0] + "\t"); Console.WriteLine(WinV + " - " + WinH);
        Reiniciar();
    }//fin del metodo WILDCARD

    public void Final(){                                                            //metodo para Jugar la Final
        Console.WriteLine("\n*********************** GRAN FINAL ***************************");
        Console.WriteLine("\t\t     {0} {1} {2}\n", Clasificados[0], "-", Ganador[0]);
        Console.ReadKey();
        do { Versus(Clasificados[0], Ganador[0]);
            if (V >= H) { WinV++; } if (H >= V) { WinH++; }
            Console.ReadKey();
        } while (WinV <= 2 && WinH <= 2);
        if (WinV >= WinH) { Ganador[1] = Visit; } else { Ganador[1] = Home; }
    }//fin del metodo Final
    
    public void NombreCompleto(){                                                   //metodo nombrar nombre completo del team
        if (Ganador[1] == "Richmond") { Ganador[1] = "Richmond Rabbit"; } 
        if (Ganador[1] == "Sacramento") { Ganador[1] = "Sacramento Squirrel"; }
        if (Ganador[1] == "Toronto") { Ganador[1] = "Toronto Tutle"; } 
        if (Ganador[1] == "Utah") { Ganador[1] = "Utah Urraca"; }
        if (Ganador[1] == "Vancouver") { Ganador[1] = "Vancouver Vixen"; }
    }//fin del metodo nombreCompleto

    public void Winner(){                                                           //metodo para Anunciar el Ganador de esta Playoff
        Console.WriteLine("\n{0} {1}\n{2} {3} {4}\n", "El Gran ganador es:", Ganador[1], WinV, "-", WinH);
    }//fin del metodo Winner

    public void Mostrar(){                                                          //metodo para mostrar los metodos en Orden
        LosPlayoffs();          Console.ReadKey();
        WILDCARD();             Console.ReadKey();
        Final();                
        NombreCompleto();
        Winner();
        Console.ReadKey();
        Console.WriteLine("FIN");
    }//fin del metodo Mostrar




















}//fin de la clase Playoffs



