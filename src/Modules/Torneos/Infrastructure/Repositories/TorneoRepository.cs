using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LigaBetPlay.src.Modules.Torneos.Application.Interfaces;
using LigaBetPlay.src.Modules.Torneos.Domain.Entities;
using LigaBetPlay.src.Shared.Context;
using Microsoft.EntityFrameworkCore;




namespace LigaBetPlay.src.Modules.Torneos.Infrastructure.Repositories;

public class TorneoRepository : ITorneoRepository
{
    private readonly AppDbContext _context;

    public TorneoRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Torneo?> GetByIdAsyn(int id)
    {
        return await _context.Torneos
            .FirstOrDefaultAsync(t => t.ID == id);
    }

    public async Task<IEnumerable<Torneo?>> GetAllAsync() =>
        await _context.Torneos.ToListAsync();
    public void Add(Torneo torneo) =>
        _context.Torneos.Add(torneo);

    public void Remove(Torneo torneo) =>
        _context.Torneo.Remove(torneo);

    public void Update(Torneo torneo) =>
        _context.SaveChanges();

    public async Task SaveAsync() =>
    await _context.SaveChangesAsync();
}
