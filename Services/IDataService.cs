using System.Collections.Generic;
using System.Threading.Tasks;
using PuneStrayCare.Models;

namespace PuneStrayCare.Services
{
    public interface IDataService
    {
        string CurrentCity { get; set; }

        Task<IEnumerable<StrayAnimal>> GetAnimalsAsync();
        Task AddAnimalAsync(StrayAnimal animal);
        Task UpdateAnimalAsync(StrayAnimal animal);

        Task<IEnumerable<Ambulance>> GetAmbulancesAsync();
        Task UpdateAmbulanceAsync(Ambulance ambulance);

        Task<IEnumerable<FosterHome>> GetFosterHomesAsync();
        Task AddFosterHomeAsync(FosterHome home);
        Task UpdateFosterHomeAsync(FosterHome home);

        Task<IEnumerable<EmergencyCall>> GetEmergencyCallsAsync();
        Task AddEmergencyCallAsync(EmergencyCall call);
        Task UpdateEmergencyCallAsync(EmergencyCall call);
    }
}
