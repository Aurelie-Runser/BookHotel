using BookHotelApi.Models;
using BookHotelApi.Repository;
using BookHotelApi.DTOs;
using System.ComponentModel.DataAnnotations;

namespace BookHotelApi.Services
{
    public class AssociateService
    {
        private readonly AssociateRepo _associateRepo;

        public AssociateService(AssociateRepo associateRepo)
        {
            _associateRepo = associateRepo;
        }

        public void AddAssociate(List<int> extrasId, int bookingId)
        {
            try
            {
                var associates = AssociateMapper.ToAssociateEntity(extrasId, bookingId);
                
                _associateRepo.AddAssociate(associates);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Une erreur a été rencontrée lors de l'association des extras lors de la création de la réservation.", ex);
            }
        }

        // public void UpdateAssociates(List<AssociateBatchUpdateDto> extrasUpdate)
        // {
        //     var allAssociates = _associateRepo.GetAssociates();
        //     if (allAssociates == null)
        //         throw new KeyNotFoundException("Aucun extra trouvé.");

        //     var extrasToUpdate = new List<Associate>();

        //     foreach (var extraDto in extrasUpdate)
        //     {
        //         var extra = allAssociates.FirstOrDefault(e => e.AssociateId == extraDto.AssociateId);
        //         if (extra == null)
        //             throw new KeyNotFoundException($"L'extra avec l'ID {extraDto.AssociateId} n'existe pas.");

        //         extra.AssociateName = extraDto.AssociateName;
        //         extra.AssociateDescription = extraDto.AssociateDescription;
        //         extrasToUpdate.Add(extra);
        //     }

        //     try
        //     {
        //         _associateRepo.UpdateAssociates(extrasToUpdate);
        //     }
        //     catch (Exception ex)
        //     {
        //         throw new InvalidOperationException("Une erreur a été rencontrée lors de la mise à jour des extras.", ex);
        //     }
        // }

        // public void DeleteAssociate(int extraId)
        // {
        //     var extra = _associateRepo.GetAssociateById(extraId);
        //     if (extra == null)
        //         throw new KeyNotFoundException("L'extra n'existe pas.");

        //     try
        //     {
        //         _associateRepo.DeleteAssociate(extra);
        //     }
        //     catch (Exception ex)
        //     {
        //         throw new InvalidOperationException("Une erreur a été rencontrée lors de la suppression de l'extra.", ex);
        //     }
        // }

    }
}

