//clase Organizar
class Organizar{
    public String[] equipo = {"R", "S", "T", "U", "V"};                                        //Variables de nombre de los equipo
    public int[] win = new int[5];                                                             //victorias de los equipo
    public int[] lose = new int[5];                                                            //derrotas de los equipo
    public int[] care = new int[5];                                                            //carreras de los equipos
    public String CHA = " ";                                                                    //variable vacio
    public int vac = 0;                                                                         //variable cero
    public int valA, valB,var1 =2, var2 = 3;                                                    //variable contadores
    public String[] pos = {"1ro", "2do", "3ro", "4to", "5to"};                                  //Variables de posiciones

    public void Ordenar(){                                      //Metodo para organizar los equipo en orden

        for (int cont = 0; cont <= 4; cont++)
        {
            valA = 0; valB = 1;
            for (int sum = 0; sum <= 3; sum++)
            {
                if (win[valA] < win[valB] || win[valA] == win[valB] && care[valA] < care[valB])
                {
                    CHA = equipo[valA]; equipo[valA] = equipo[valB]; equipo[valB] = CHA;
                    vac = win[valA]; win[valA] = win[valB]; win[valB] = vac;
                    vac = care[valA]; care[valA] = care[valB]; care[valB] = vac;
                }
                valA++; valB++;
            }
        }
        for (int cont = 0; cont <= 4; cont++) { lose[cont] = win[cont] - 16; }             //contador para contar las derratas de c/a team

    }//fin del metodo Ordenar

    public void Mostrar(){                                      //Metodo para mostrar los equipo
        Console.WriteLine("\nOrdenado");
        for (int cont = 0; cont <= 4; cont++)
        { Console.WriteLine("{0}{1} {2}{3}{4}{5} {6}{7}", equipo[cont], ":", win[cont], "W", lose[cont], "L", care[cont], "C"); }
        
    }//fin del metodo Mostrar

    public void Nombrar(){                                       //Metodo para Nombrar los equipo
        for (int cont = 0; cont <= 4; cont++){
            if (equipo[cont] == "R") { equipo[cont] = "Richmond"; }
            if (equipo[cont] == "S") { equipo[cont] = "Sacramento"; }
            if (equipo[cont] == "T") { equipo[cont] = "Toronto"; }
            if (equipo[cont] == "U") { equipo[cont] = "Utah"; }
            if (equipo[cont] == "V") { equipo[cont] = "Vancouver"; }
        }
    }//fin del metodo Nombrar


    public void Clasificado() {                                  //Metodo para mostrar los clasificados de c/a team
        Console.WriteLine("\nClasificados");
        for (int cont = 0; cont <= 2; cont++) { Console.Write("{0}{1} {2}\t\t", pos[cont], ": ", equipo[cont]); }
    }//fin del metodo Clasificado

}//fin de la clase Organizar