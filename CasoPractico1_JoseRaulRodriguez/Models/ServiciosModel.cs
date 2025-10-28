using Microsoft.AspNetCore.Http.HttpResults;
using System;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace CasoPractico1_JoseRaulRodriguez.Models
{
    public class ServiciosModel
    {

        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; } 
        public decimal Monto { get; set; }
        public decimal IVA { get; set; }
        public int Especialidad { get; set; }
        public string Especialista { get; set; }
        public string Clinica { get; set; } 
        public DateTime FechaDeRegistro { get; set; }
        public DateTime FechaDeModificacion { get; set; }
        public bool Estado { get; set; }

//        CREATE TABLE SERVICIOS(
//    Id INT AUTO_INCREMENT PRIMARY KEY,
//    Nombre VARCHAR(100) NOT NULL,
//    Descripcion VARCHAR(200) NOT NULL,
//    Monto DECIMAL(18,2) NOT NULL,
//    IVA DECIMAL(18,2) NOT NULL,
//    Especialidad INT NOT NULL,
//    Especialista VARCHAR(200) NOT NULL,
//    Clinica VARCHAR(100) NOT NULL,
//    FechaDeRegistro DATETIME NOT NULL,
//    FechaDeModificacion DATETIME,
//    Estado BOOLEAN
//);

    }
}
