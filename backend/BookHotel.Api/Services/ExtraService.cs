using BookHotelApi.Models;
using BookHotelApi.Repository.Interface;
using BookHotelApi.DTOs;
using System.ComponentModel.DataAnnotations;
using Microsoft.Extensions.Caching.Memory;

namespace BookHotelApi.Services
{
    public class ExtraService
    {
        private readonly IExtraRepo _extraRepo;
        private readonly IMemoryCache _cache;

        private const string CacheKeyExtrasList = "extras_list";
        private static readonly TimeSpan CacheDuration = TimeSpan.FromMinutes(10);

        public ExtraService(IExtraRepo extraRepo, IMemoryCache cache)
        {
            _extraRepo = extraRepo;
            _cache = cache;
        }

        public List<ExtraDto>? GetExtras()
        {
            return _cache.GetOrCreate(CacheKeyExtrasList, entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = CacheDuration;
                var extras = _extraRepo.GetExtras();
                if (extras == null) return null;
                return extras.Select(ExtraMapper.ToExtraDto).ToList();
            });
        }


        public void AddExtra(Extra extraAdd)
        {
            try
            {
                if (_extraRepo.IsSameNameExists(extraAdd.ExtraName))
                    throw new ValidationException("Un extra avec ce nom existe déjà.");

                _extraRepo.AddExtra(extraAdd);
                _cache.Remove(CacheKeyExtrasList);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Une erreur a été rencontrée lors de la création de l'extra.", ex);
            }
        }

        public void UpdateExtra(int extraId, ExtraReceiveDto extraUpdate)
        {

            try
            {
                var extra = _extraRepo.GetExtraById(extraId);
                if (extra == null)
                    throw new KeyNotFoundException("L'extra n'existe pas.");

                if (_extraRepo.IsSameNameExists(extraUpdate.ExtraName, extraId))
                    throw new ValidationException("Un extra avec ce nom existe déjà.");

                ExtraMapper.UpdateExtraEntity(extra, extraUpdate);
                _extraRepo.UpdateExtra(extra);
                _cache.Remove(CacheKeyExtrasList);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Une erreur a été rencontrée lors de la mise à jour de l'extra.", ex);
            }
        }

        public void UpdateExtras(List<ExtraBatchUpdateDto> extrasUpdate)
        {
            var allExtras = _extraRepo.GetExtras();
            if (allExtras == null)
                throw new KeyNotFoundException("Aucun extra trouvé.");

            var extrasToUpdate = new List<Extra>();

            foreach (var extraDto in extrasUpdate)
            {
                var extra = allExtras.FirstOrDefault(e => e.ExtraId == extraDto.ExtraId);
                if (extra == null)
                    throw new KeyNotFoundException($"L'extra avec l'ID {extraDto.ExtraId} n'existe pas.");

                extra.ExtraName = extraDto.ExtraName;
                extra.ExtraDescription = extraDto.ExtraDescription;
                extra.ExtraPrice = extraDto.ExtraPrice;
                extrasToUpdate.Add(extra);
            }

            try
            {
                _extraRepo.UpdateExtras(extrasToUpdate);
                _cache.Remove(CacheKeyExtrasList);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Une erreur a été rencontrée lors de la mise à jour des extras.", ex);
            }
        }

        public void DeleteExtra(int extraId)
        {
            var extra = _extraRepo.GetExtraById(extraId);
            if (extra == null)
                throw new KeyNotFoundException("L'extra n'existe pas.");

            try
            {
                _extraRepo.DeleteExtra(extra);
                _cache.Remove(CacheKeyExtrasList);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Une erreur a été rencontrée lors de la suppression de l'extra.", ex);
            }
        }
    }
}

