using BookHotelApi.Models;
using BookHotelApi.Repository.Interface;
using BookHotelApi.DTOs;
using System.ComponentModel.DataAnnotations;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;

namespace BookHotelApi.Services
{
    public class ExtraService
    {
        private readonly IExtraRepo _extraRepo;
        private readonly IMemoryCache _cache;
        private readonly ILogger<ExtraService> _logger;

        private const string CacheKeyExtrasList = "extras_list";
        private static readonly TimeSpan CacheDuration = TimeSpan.FromMinutes(10);

        public ExtraService(IExtraRepo extraRepo, IMemoryCache cache, ILogger<ExtraService> logger)
        {
            _extraRepo = extraRepo;
            _cache = cache;
            _logger = logger;
        }

        public List<ExtraDto>? GetExtras()
        {
            _logger.LogInformation("BH: Tentative récupération des extras");

            return _cache.GetOrCreate(CacheKeyExtrasList, entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = CacheDuration;
                var extras = _extraRepo.GetExtras();
                if (extras == null)
                {
                    _logger.LogWarning("BH: Aucun extra trouvé");
                    return null;
                }

                var result = extras.Select(ExtraMapper.ToExtraDto).ToList();
                _logger.LogInformation("BH: Récupération des extras réussie avec succès ({Count})", result.Count);
                return result;
            });
        }


        public void AddExtra(Extra extraAdd)
        {
            _logger.LogInformation("BH: Tentative création extra {ExtraName}", extraAdd.ExtraName);

            try
            {
                if (_extraRepo.IsSameNameExists(extraAdd.ExtraName))
                {
                    _logger.LogWarning("BH: Extra déjà existant lors de la création {ExtraName}", extraAdd.ExtraName);
                    throw new ValidationException("Un extra avec ce nom existe déjà.");
                }

                _extraRepo.AddExtra(extraAdd);
                _cache.Remove(CacheKeyExtrasList);

                _logger.LogInformation("BH: Extra créé avec succès {ExtraName}", extraAdd.ExtraName);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "BH: Erreur lors de la création de l'extra {ExtraName}", extraAdd.ExtraName);
                throw new InvalidOperationException("Une erreur a été rencontrée lors de la création de l'extra.", ex);
            }
        }

        public void UpdateExtra(int extraId, ExtraReceiveDto extraUpdate)
        {
            _logger.LogInformation("BH: Tentative mise à jour extra {ExtraId}", extraId);

            try
            {
                var extra = _extraRepo.GetExtraById(extraId);
                if (extra == null)
                {
                    _logger.LogWarning("BH: Extra introuvable {ExtraId}", extraId);
                    throw new KeyNotFoundException("L'extra n'existe pas.");
                }

                if (_extraRepo.IsSameNameExists(extraUpdate.ExtraName, extraId))
                {
                    _logger.LogWarning("BH: Extra déjà existant lors de la mise à jour {ExtraName} {ExtraId}", extraUpdate.ExtraName, extraId);
                    throw new ValidationException("Un extra avec ce nom existe déjà.");
                }

                ExtraMapper.UpdateExtraEntity(extra, extraUpdate);
                _extraRepo.UpdateExtra(extra);
                _cache.Remove(CacheKeyExtrasList);

                _logger.LogInformation("BH: Extra mis à jour avec succès {ExtraId}", extraId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "BH: Erreur lors de la mise à jour de l'extra {ExtraId}", extraId);
                throw new InvalidOperationException("Une erreur a été rencontrée lors de la mise à jour de l'extra.", ex);
            }
        }

        public void UpdateExtras(List<ExtraBatchUpdateDto> extrasUpdate)
        {
            _logger.LogInformation("BH: Tentative mise à jour multiple des extras ({Count})", extrasUpdate.Count);

            var allExtras = _extraRepo.GetExtras();
            if (allExtras == null)
            {
                _logger.LogWarning("BH: Aucun extra trouvé pour mise à jour multiple");
                throw new KeyNotFoundException("Aucun extra trouvé.");
            }

            var extrasToUpdate = new List<Extra>();

            foreach (var extraDto in extrasUpdate)
            {
                var extra = allExtras.FirstOrDefault(e => e.ExtraId == extraDto.ExtraId);
                if (extra == null)
                {
                    _logger.LogWarning("BH: Extra introuvable lors de la mise à jour multiple {ExtraId}", extraDto.ExtraId);
                    throw new KeyNotFoundException($"L'extra avec l'ID {extraDto.ExtraId} n'existe pas.");
                }

                extra.ExtraName = extraDto.ExtraName;
                extra.ExtraDescription = extraDto.ExtraDescription;
                extra.ExtraPrice = extraDto.ExtraPrice;
                extrasToUpdate.Add(extra);
            }

            try
            {
                _extraRepo.UpdateExtras(extrasToUpdate);
                _cache.Remove(CacheKeyExtrasList);
                _logger.LogInformation("BH: Mise à jour des extras terminée avec succès ({Count})", extrasToUpdate.Count);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "BH: Erreur lors de la mise à jour des extras");
                throw new InvalidOperationException("Une erreur a été rencontrée lors de la mise à jour des extras.", ex);
            }
        }

        public void DeleteExtra(int extraId)
        {
            _logger.LogInformation("BH: Tentative suppression extra {ExtraId}", extraId);

            var extra = _extraRepo.GetExtraById(extraId);
            if (extra == null)
            {
                _logger.LogWarning("BH: Extra introuvable {ExtraId}", extraId);
                throw new KeyNotFoundException("L'extra n'existe pas.");
            }

            try
            {
                _extraRepo.DeleteExtra(extra);
                _cache.Remove(CacheKeyExtrasList);
                _logger.LogInformation("BH: Suppression extra réussie avec succès {ExtraId}", extraId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "BH: Erreur lors de la suppression de l'extra {ExtraId}", extraId);
                throw new InvalidOperationException("Une erreur a été rencontrée lors de la suppression de l'extra.", ex);
            }
        }
    }
}

