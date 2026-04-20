using MyFirstApi.Dtos;
using MyFirstApi.Models;

namespace MyFirstApi.Services
{
    public interface IGameValidator
    {
        void ValidateCreate(CreateGameDto dto);
        void ValidateUpdate(UpdateGameDto dto, Game existing);
        void ValidatePatch(PatchGameDto dto, Game existing);
    }
}
