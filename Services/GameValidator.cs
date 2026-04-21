using System;
using System.Collections.Generic;
using System.Linq;
using MyFirstApi.Dtos;
using MyFirstApi.Models;

namespace MyFirstApi.Services
{
    public class GameValidator : IGameValidator
    {
        public void ValidateCreate(CreateGameDto dto)
        {
            EnsureNameUnique(dto.Name);

            var errors = new Dictionary<string, List<string>>();
            ValidateName(dto.Name, errors);
            ValidatePrice(dto.CostPrice, errors);
            ValidateReleaseDate(dto.ReleaseDate, errors);

            ThrowIfErrors(errors);
        }

        public void ValidateUpdate(UpdateGameDto dto, Game existing)
        {
            EnsureNameUnique(dto.Name, existing.Id);

            var errors = new Dictionary<string, List<string>>();
            ValidateName(dto.Name, errors);
            ValidatePrice(dto.CostPrice, errors);
            ValidateReleaseDate(dto.ReleaseDate, errors);

            ThrowIfErrors(errors);
        }

        public void ValidatePatch(PatchGameDto dto, Game existing)
        {
            var errors = new Dictionary<string, List<string>>();

            if (dto.Name != null)
            {
                ValidateName(dto.Name, errors);
                if (!string.IsNullOrWhiteSpace(dto.Name))
                {
                    EnsureNameUnique(dto.Name, existing.Id);
                }
            }

            if (dto.CostPrice != null)
            {
                ValidatePrice(dto.CostPrice.Value, errors);
            }

            if (dto.ReleaseDate != null)
            {
                ValidateReleaseDate(dto.ReleaseDate.Value, errors);
            }

            ThrowIfErrors(errors);
        }

        private static void EnsureNameUnique(string name, Guid? existingId = null)
        {
            if (GameStore.Games.Any(g => (!existingId.HasValue || g.Id != existingId.Value) &&
                                         g.Name.Equals(name, StringComparison.OrdinalIgnoreCase)))
            {
                throw new ConflictException($"A game with the name '{name}' already exists.", "Name", name);
            }
        }

        private static void ValidateName(string name, Dictionary<string, List<string>> errors)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                AddError(errors, nameof(name), "Game Name cannot be empty.");
            }
        }

        private static void ValidatePrice(decimal price, Dictionary<string, List<string>> errors)
        {
            var priceErrors = new List<string>();
            if (price < 0)
            {
                priceErrors.Add("CostPrice cannot be negative.");
            }
            if (price > 1000)
            {
                priceErrors.Add("CostPrice cannot exceed 1000.");
            }
            if (priceErrors.Count > 0)
            {
                errors[nameof(price)] = priceErrors;
            }
        }

        private static void ValidateReleaseDate(DateOnly date, Dictionary<string, List<string>> errors)
        {
            if (date > DateOnly.FromDateTime(DateTime.UtcNow))
            {
                AddError(errors, nameof(date), "ReleaseDate cannot be in the future.");
            }
        }

        private static void AddError(Dictionary<string, List<string>> errors, string key, string message)
        {
            if (!errors.TryGetValue(key, out var list))
            {
                list = new List<string>();
                errors[key] = list;
            }
            list.Add(message);
        }

        private static void ThrowIfErrors(Dictionary<string, List<string>> errors)
        {
            if (errors.Count > 0)
            {
                throw new ValidationException("One or more validation errors occurred.", errors);
            }
        }
    }
}
