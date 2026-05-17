using ComputerApi.DTOs;

namespace ComputerApi.Services;

public interface IPcService
{
    Task<IEnumerable<PcListItemDto>> GetAllPcsAsync();
    Task<PcDetailDto?> GetPcWithComponentsAsync(int id);
    Task<PcListItemDto> CreatePcAsync(CreatePcDto dto);
    Task<PcListItemDto?> UpdatePcAsync(int id, UpdatePcDto dto);
    Task<bool> DeletePcAsync(int id);
}