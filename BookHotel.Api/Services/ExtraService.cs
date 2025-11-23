using BookHotelApi.Models;
using BookHotelApi.Repository;
using BookHotelApi.DTOs;
using System.ComponentModel.DataAnnotations;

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


        public void AddExtra(Extra extraAdd)
        {
            try
            {
                if (_extraRepo.IsSameNameExists(extraAdd.ExtraName))
                    throw new ValidationException("un extra avec le même nom existe déjà.");

                _extraRepo.AddExtra(extraAdd);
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
                    throw new ValidationException("un extra avec le même nom existe déjà.");

                ExtraMapper.UpdateExtraEntity(extra, extraUpdate);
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
                throw new KeyNotFoundException("L'extra n'existe pas.");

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

