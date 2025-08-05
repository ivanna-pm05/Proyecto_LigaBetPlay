using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LigaBetPlay.src.Modules.Jugadores.Application.Repositories;
using LigaBetPlay.src.Modules.Jugadores.Application.Services;
using LigaBetPlay.src.Modules.Jugadores.Domain.Entities;
using LigaBetPlay.src.Shared.Context;

namespace Proyecto_LigaBetPlay.src.Modules.Jugadores.UI;

public class MenuJugadores
{
    private readonly AppDbContext _context;
    readonly JugadorRepository repo = null!;
    readonly JugadorService service = null!;
    public MenuJugadores(AppDbContext context)
    {
        _context = context;
        repo = new JugadorRepository(context);
        service = new JugadorService(repo);
    }
    }
