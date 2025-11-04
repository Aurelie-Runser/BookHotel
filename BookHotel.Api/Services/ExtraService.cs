using BookHotelApi.Models;
using BookHotelApi.Repository;
using BookHotelApi.DTOs;

namespace BookHotelApi.Services
{
    public class ExtraService
    {
        private readonly ExtraRepo _extraRepo;

        public ExtraService(ExtraRepo extraRepo)
        {
            _extraRepo = extraRepo;
        }

        public List<ExtraDto>? GetExtras()
        {
            var extras = _extraRepo.GetExtras();
            if (extras == null) return null;

            return extras.Select(ExtraMapper.ToExtraDto).ToList();
        }

        public ExtraDto? GetExtraById(int extraId)
        {
            var extra = _extraRepo.GetExtraById(extraId);
            if (extra == null) return null;

            return ExtraMapper.ToExtraDto(extra);
        }

        public void AddExtra(Extra extraAdd)
        {
            var extras = _extraRepo.GetExtras()?.Find(e => e.ExtraName == extraAdd.ExtraName);

            if (extras != null)
                throw new InvalidOperationException("Un extra avec le même nom existe déjà.");

            try
            {
                _extraRepo.AddExtra(extraAdd);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Une erreur a été rencontrée lors de la création de l'extra.", ex);
            }
        }

        public void UpdateExtra(int extraId, ExtraUpdateDto extraUpdate)
        {
            var extra = _extraRepo.GetExtraById(extraId);
            if (extra == null)
                throw new InvalidOperationException("L'extra n'existe pas.");

            ExtraMapper.UpdateExtraEntity(extra, extraUpdate);

            try
            {
                _extraRepo.UpdateExtra(extra);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Une erreur a été rencontrée lors de la mise à jour de l'extra.", ex);
            }
        }

        public void DeleteExtra(int extraId)
        {
            var extra = _extraRepo.GetExtraById(extraId);
            if (extra == null)
                throw new InvalidOperationException("L'extra n'existe pas.");

            try
            {
                _extraRepo.DeleteExtra(extra);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Une erreur a été rencontrée lors de la suppression de l'extra.", ex);
            }
        }
    }
}

