using ComputerApi.Data;
using ComputerApi.DTOs;
using ComputerApi.Models;
using Microsoft.EntityFrameworkCore;

namespace ComputerApi.Services;

public class PcService : IPcService
{
    private readonly AppDbContext _context;

    public PcService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<PcListItemDto>> GetAllPcsAsync()
    {
        return await _context.Pcs
            .Select(p => new PcListItemDto
            {
                Id        = p.Id,
                Name      = p.Name,
                Weight    = p.Weight,
                Warranty  = p.Warranty,
                CreatedAt = p.CreatedAt,
                Stock     = p.Stock
            })
            .ToListAsync();
    }

    public async Task<PcDetailDto?> GetPcWithComponentsAsync(int id)
    {
        var pc = await _context.Pcs
            .Include(p => p.PcComponents)
                .ThenInclude(pc => pc.Component)
                    .ThenInclude(c => c.Manufacturer)
            .Include(p => p.PcComponents)
                .ThenInclude(pc => pc.Component)
                    .ThenInclude(c => c.ComponentType)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (pc is null)
            return null;

        return new PcDetailDto
        {
            Id        = pc.Id,
            Name      = pc.Name,
            Weight    = pc.Weight,
            Warranty  = pc.Warranty,
            CreatedAt = pc.CreatedAt,
            Stock     = pc.Stock,
            Components = pc.PcComponents.Select(pc => new PcComponentDto
            {
                Amount = pc.Amount,
                Component = new ComponentDto
                {
                    Code        = pc.Component.Code,
                    Name        = pc.Component.Name,
                    Description = pc.Component.Description,
                    Manufacturer = new ManufacturerDto
                    {
                        Id             = pc.Component.Manufacturer.Id,
                        Abbreviation   = pc.Component.Manufacturer.Abbreviation,
                        FullName       = pc.Component.Manufacturer.FullName,
                        FoundationDate = pc.Component.Manufacturer.FoundationDate
                    },
                    Type = new ComponentTypeDto
                    {
                        Id           = pc.Component.ComponentType.Id,
                        Abbreviation = pc.Component.ComponentType.Abbreviation,
                        Name         = pc.Component.ComponentType.Name
                    }
                }
            }).ToList()
        };
    }

    public async Task<PcListItemDto> CreatePcAsync(CreatePcDto dto)
    {
        var pc = new Pc
        {
            Name      = dto.Name,
            Weight    = dto.Weight,
            Warranty  = dto.Warranty,
            CreatedAt = dto.CreatedAt,
            Stock     = dto.Stock
        };

        _context.Pcs.Add(pc);
        await _context.SaveChangesAsync();

        return new PcListItemDto
        {
            Id        = pc.Id,
            Name      = pc.Name,
            Weight    = pc.Weight,
            Warranty  = pc.Warranty,
            CreatedAt = pc.CreatedAt,
            Stock     = pc.Stock
        };
    }

    public async Task<PcListItemDto?> UpdatePcAsync(int id, UpdatePcDto dto)
    {
        var pc = await _context.Pcs.FindAsync(id);
        if (pc is null)
            return null;

        pc.Name      = dto.Name;
        pc.Weight    = dto.Weight;
        pc.Warranty  = dto.Warranty;
        pc.CreatedAt = dto.CreatedAt;
        pc.Stock     = dto.Stock;

        await _context.SaveChangesAsync();

        return new PcListItemDto
        {
            Id        = pc.Id,
            Name      = pc.Name,
            Weight    = pc.Weight,
            Warranty  = pc.Warranty,
            CreatedAt = pc.CreatedAt,
            Stock     = pc.Stock
        };
    }

    public async Task<bool> DeletePcAsync(int id)
    {
        var pc = await _context.Pcs.FindAsync(id);
        if (pc is null)
            return false;

        _context.Pcs.Remove(pc);
        await _context.SaveChangesAsync();
        return true;
    }
}