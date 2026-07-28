using MGNREGA.Models;
using MGNREGA.Models.ViewModel;

namespace MGNREGA.Repositories
{
    public interface IEntryRepository
    {
        IReadOnlyList<MGNAREGA_Stat> GetAll();

        //List<ApplicationViewModel> GetByStatus(string status);

        //ApplicationViewModel GetById(string id);

        /// <summary>
        /// Creates the entry if Id is empty, otherwise merges/updates the
        /// existing record. This is what allows each wizard step to be
        /// "partially inserted" into the dummy DB.
        /// </summary>
        //ApplicationViewModel Save(ApplicationViewModel entry);

        //bool Delete(string id);
    }
}
