using EA.Atrium.Model.Person;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EA.Atrium.Services.Person
{
    public interface IAtriumPersonService
    {
        /// <summary>
        /// create a person
        /// </summary>
        Task<AtriumResult> CreatePersonAsync(AtriumPerson person);

        /// <summary>
        /// get a full person by WashU People ID
        /// </summary>
        /// <remarks>
        /// does not return transactions
        /// </remarks>
        Task<AtriumResult<AtriumPerson>> RetrievePersonAsync(int wupeopleId, RetrievePersonFlags retrievePersonFlags);


        /// <summary>
        /// update person
        /// </summary>
        Task<AtriumResult> UpdatePersonAsync(AtriumPerson person);

        /// <summary>
        /// assign new accounts to a person
        /// </summary>
        Task<AtriumResult> AssignAccountsAsync(int wupeopleId, List<AtriumPersonAccount> atriumPersonAccounts);

        /// <summary>
        /// revoke tags from a person
        /// </summary>
        /// <param name="wupeopleid"></param>
        /// <param name="atriumPersonTagsToRevoke"></param>
        Task<AtriumResult> RevokeTagsAsync(int wupeopleid, List<AtriumPersonTag> atriumPersonTagsToRevoke);

        /// <summary>
        /// Update to a person
        /// </summary>
        Task<AtriumResult> UpdateAccountsAsync(int wupeopleId, List<AtriumPersonAccount> atriumPersonAccounts);

    }
}

// todo:
// add UpdateAccountsAsync to IAtriumPersonService - DONE
// add UpdateAccountsRequest/Response (based on AssignAccountsRequest/Response) -- look at the API docs! - STARTED
//      add status as int; remove amount - Almost
// add url string to AtriumPersonService.cs - DONE
// add UpdateAccountsAsync method to AtriumPersonService class (at the bottom) - DONE
// implement UpdateAccountsAsync using AssignAccountsAsync as template - STARTED
