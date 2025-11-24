using System;

namespace PhysOps.Services.Atrium
{
    /// <summary>
    /// atrium service
    /// </summary>
    public interface IAtriumService
    {
        /// <summary>
        /// update a person in atrium
        /// </summary>
        Task UpdatePerson(int wuPeopleId);

    }
}
