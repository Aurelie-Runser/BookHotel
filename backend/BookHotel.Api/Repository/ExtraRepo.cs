using BookHotelApi.Data;
using BookHotelApi.Models;
using BookHotelApi.Repository.Interface;

namespace BookHotelApi.Repository
{
    public class ExtraRepo : IExtraRepo
    {
        private readonly BookHotelApiContext _context;

        public ExtraRepo(BookHotelApiContext context)
        {
            _context = context;
        }

        public List<Extra>? GetExtras()
        {
            return _context.Extras.ToList();
        }

        public Extra? GetExtraById(int extraId)
        {
            var extra = _context.Extras.FirstOrDefault(e => e.ExtraId == extraId);
            return extra;
        }

        public bool IsSameNameExists(string extraName, int? extraId = null)
        {
            return _context.Extras.Any(e => 
                e.ExtraName == extraName &&
                (!extraId.HasValue || e.ExtraId != extraId.Value)
            );
        }

        public void AddExtra(Extra extraAdd)
        {
            try
            {
                _context.Extras.Add(extraAdd);
                _context.SaveChanges();
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Une erreur a été rencontrée lors de la création de l'extra.", ex);
            }
        }

        public void UpdateExtra(Extra extra)
        {
            try
            {
                _context.Extras.Update(extra);
                _context.SaveChanges();
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Une erreur a été rencontrée lors de la mise à jour de l'extra.", ex);
            }
        }

        public void UpdateExtras(List<Extra> extras)
        {
            try
            {
                _context.Extras.UpdateRange(extras);
                _context.SaveChanges();
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Une erreur a été rencontrée lors de la mise à jour des extras.", ex);
            }
        }

        public void DeleteExtra(Extra extra)
        {
            try
            {
                _context.Extras.Remove(extra);
                _context.SaveChanges();
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Une erreur a été rencontrée lors de la suppression de l'extra.", ex);
            }
        }

        public bool IsExtrasValid(List<int>? extrasId)
        {
            return _context.Extras
                .Where(e => extrasId.Contains(e.ExtraId))
                .Select(e => e.ExtraId)
                .Any();
        }
    }
}

