using BookHotelApi.Models;
using BookHotelApi.Repository.Interface;
using BookHotelApi.Services.Interface;
using BookHotelApi.DTOs;
using System.ComponentModel.DataAnnotations;
using Microsoft.IdentityModel.Tokens;

namespace BookHotelApi.Services
{
    public class AssociateService : IAssociateService
    {
        private readonly IAssociateRepo _associateRepo;
        private readonly IExtraRepo _extraRepo;

        public AssociateService(IAssociateRepo associateRepo, IExtraRepo extraRepo)
        {
            _associateRepo = associateRepo;
            _extraRepo = extraRepo;
        }

        public void AddAssociates(List<int> extrasId, int bookingId)
        {
            try
            {
                if( !_extraRepo.IsExtrasValid(extrasId) )
                    throw new ValidationException($"Des extras n'existent pas ou plus. Veuillez choisisir des extras actuellement valide.");

                var associates = AssociateMapper.ToAssociateEntity(extrasId, bookingId);
                
                _associateRepo.AddAssociates(associates);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Une erreur a été rencontrée lors de l'association des extras lors de la création de la réservation.", ex);
            }
        }

        public void UpdateAssociates(List<int>? extrasId, int bookingId)
        {
            try
            {
                // Si tous les extras sont supprimés
                var associatesCurrent = _associateRepo.GetAssociatesByBookingId(bookingId);
                if (extrasId.IsNullOrEmpty() && !associatesCurrent.IsNullOrEmpty())
                {
                    _associateRepo.DeleteAssociates(associatesCurrent);
                    return;
                }

                if( !_extraRepo.IsExtrasValid(extrasId) )
                    throw new ValidationException($"Des extras n'existent pas ou plus. Veuillez choisisir des extras actuellement valide.");

                // ExtraId actuels
                var currentExtraIds = associatesCurrent.Select(a => a.AssociateExtraId).ToList();

                // Les extras supprimés
                var extrasToRemove = associatesCurrent
                    .Where(a => !extrasId!.Contains(a.AssociateExtraId ?? 0))
                    .ToList();

                if (extrasToRemove.Any())
                    _associateRepo.DeleteAssociates(extrasToRemove);
                
                // les extras ajoutés
                var extraToAdd = extrasId!.Where(id => !currentExtraIds.Contains(id)).ToList();
                var newExtras = AssociateMapper.ToAssociateEntity(extraToAdd, bookingId);

                if (extraToAdd.Any())
                    _associateRepo.AddAssociates(newExtras);

                _associateRepo.UpdateAssociates();
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Une erreur a été rencontrée lors de la mise à jour des extras.", ex);
            }
        }

        // LA SUPPRESSION DES ASSOCIATES LORS DE LA SUPPRESSION D'UN BOOKING SE FAIT AUTOMATIQUEMENT VIA EF CORE
    }
}

