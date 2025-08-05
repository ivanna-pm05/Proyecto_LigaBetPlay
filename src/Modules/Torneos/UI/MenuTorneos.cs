using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Threading.Tasks;
using LigaBetPlay.src.Modules.Torneos.Application.Interfaces;
using Proyecto_LigaBetPlay.src.Modules.Torneos.Application.Service;
using LigaBetPlay.src.Modules.Torneos.Domain.Entities;
using LigaBetPlay.src.Shared.Context;


namespace Proyecto_LigaBetPlay.src.Modules.Torneos.UI;

public class MenuTorneos
{
    private readonly AppDbContext _context;
    readonly TorneoRepository repo = null!;
    readonly TorneoService service = null!;
    public MenuTorneos(AppDbContext context)
    {
        _context = context;
        repo = new TorneoRepository(context);
        service = new TorneoService(repo);
    }
    public async Task RenderMenu()
    {
        bool salir = false;
        while (!salir)
        {
            Console.WriteLine("""
            +====================================+
            |     ⚽     Menu Torneos     ⚽     |
            +====================================+
            | 1) Add Torneo                      |
            | 2) Buscar Torneos                  |
            | 3) Eliminar Torneos                |
            | 4) Actualizar Torneos              |
            | 5) Regresar al Menu Principal      |
            +====================================+

            Seleccione una Opcion
            ->
            """);
            int op = int.Parse(Console.ReadLine()!);

            switch (op)
            {
                case 1:
                    Console.Write("Nombre Torneo: ");
                    string? nombre = Console.ReadLine();
                    Console.Write("Tipo: ");
                    string? type = Console.ReadLine();
                    Console.Write("Pais: ");
                    string? country = Console.ReadLine();
                    Console.Write("Fecha de Inicio de Torneo: ");
                    string? fechainicio = Console.ReadLine();
                    Console.Write("Fecha de Fin de Torneo: ");
                    string? fechafin = Console.ReadLine();
                    await service.RegistrarTorneoConTareaAsync(nombre!, type!, country!, Convert.ToDateTime(fechainicio!), Convert.ToDateTime(fechafin!));
                    Console.Write("✅ Torneo creado.");
                    break;
            }
        }
    }
    
}
