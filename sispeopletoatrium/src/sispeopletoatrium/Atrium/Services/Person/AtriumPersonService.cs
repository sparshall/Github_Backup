using EA.Atrium.Clients;
using EA.Atrium.Model.Person;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;

namespace EA.Atrium.Services.Person
{
    public class AtriumPersonService : IAtriumPersonService
    {

        const string CreatePersonUrl = @"/webservices/v1/cardholder/create";
        const string UpdatePersonUrl = @"/webservices/v1/cardholder/update";
        const string GetFullPersonUrl = @"/webservices/v1/cardholder/get/identifier";
        const string RevokeTagsUrl = @"/webservices/v1/cardholder/revoke/tags";
        const string AssignAccountsUrl = @"/webservices/v1/cardholder/assign/accounts";
        const string UpdateAccountsUrl = @"/webservices/v1/cardholder/update/account";

        /// <summary>
        /// AtriumPersonService
        /// </summary>
        /// <param name="atriumAPIClient">atrium api client</param>
        public AtriumPersonService(
            IAtriumAPIClient atriumAPIClient,
            ILogger<AtriumPersonService> logger
            )
        {
            _atriumAPIClient = atriumAPIClient;
            _logger = logger;
        }

        /// <summary>
        /// atrium api client
        /// </summary>
        private readonly IAtriumAPIClient _atriumAPIClient;

        /// <summary>
        /// logger
        /// </summary>
        private readonly ILogger<AtriumPersonService> _logger;

        /// <summary>
        /// create or update a person (PRIVATE)
        /// </summary>
        private async Task<AtriumResult> CreateOrUpdatePersonAsync(string url, AtriumPerson person)
        {
            var request = createTheRequest();
            var response = await invokeTheApiAsync();
            return createTheResult();

            // create the request
            CreateOrUpdatePersonRequest createTheRequest()
            {
                return new CreateOrUpdatePersonRequest(person.WuPeopleId)
                {
                    person = createPerson()
                };
            }

            // get the response
            async Task<string> invokeTheApiAsync()
            {
                return await
                    _atriumAPIClient.CallEndpointWithRequestAsync(
                    url,
                    HttpMethod.Post,
                    request);
            }

            // create the person and all their parts
            CreateOrUpdatePersonRequest.Person createPerson()
            {
                return new CreateOrUpdatePersonRequest.Person()
                {
                    information = createInformation(),
                    addresses = createAddresses(),
                    cards = createCards(),
                    demographics = createDemographics(),
                    emails = createEmails(),
                    labels = createLabels(),
                    phones = createPhones(),
                    tags = createTags()
                };
                CreateOrUpdatePersonRequest.Information createInformation()
                {
                    return new CreateOrUpdatePersonRequest.Information()
                    {
                        first_name = person.Information.FirstName,
                        middle_init = person.Information.MiddleInit,
                        last_name = person.Information.LastName,
                        dob = person.Information.DateOfBirth,
                        deactivation_date = person.Information.DeactivationDate,
                        preferred_name = person.Information.PreferredName,
                        prefix = person.Information.Prefix,
                        suffix = person.Information.Suffix,
                        status = person.Information.StatusId
                    };
                }
                List<CreateOrUpdatePersonRequest.Label> createLabels()
                {
                    return
                        person.Labels
                            .Select(l =>
                                new CreateOrUpdatePersonRequest.Label()
                                {
                                    id = l.LabelId,
                                    type = l.LabelTypeId,
                                    name = l.LabelName,
                                }
                            ).ToList();
                }
                List<CreateOrUpdatePersonRequest.Demographic> createDemographics()
                {
                    return
                        person.Demographics
                        .Select(d =>
                            new CreateOrUpdatePersonRequest.Demographic()
                            {
                                demographic = d.DemographicId,
                                option = d.Option
                            }
                        ).ToList();
                }
                List<CreateOrUpdatePersonRequest.Address> createAddresses()
                {
                    return person.Addresses
                        .Select(a =>
                            new CreateOrUpdatePersonRequest.Address()
                            {
                                type = a.Type,
                                state = a.State,
                                country = a.Country,
                                address1 = a.Address1,
                                address2 = a.Address2,
                                city = a.City,
                                zip = a.Zip
                            }
                        ).ToList();
                }
                List<CreateOrUpdatePersonRequest.Card> createCards()
                {
                    return person.Cards
                        .Select(c =>
                            new CreateOrUpdatePersonRequest.Card()
                            {
                                type = c.CardTypeId,
                                number = c.CardNumberOrValue,
                                expiration_date = c.ExpirationDate,
                                status = c.CardStatusId
                            }
                        ).ToList();
                }
                List<CreateOrUpdatePersonRequest.Email> createEmails()
                {
                    return person.Emails
                        .Select(e =>
                            new CreateOrUpdatePersonRequest.Email()
                            {
                                type = e.TypeId,
                                email_address = e.EmailAddress
                            }
                        ).ToList();
                }
                List<CreateOrUpdatePersonRequest.Phone> createPhones()
                {
                    return person.Phones
                        .Select(p =>
                            new CreateOrUpdatePersonRequest.Phone()
                            {
                                type = p.PhoneTypeId,
                                number = p.PhoneNumber
                            }
                        ).ToList();
                }
                List<CreateOrUpdatePersonRequest.Tag> createTags()
                {
                    return person.Tags
                        .Select(t =>
                            new CreateOrUpdatePersonRequest.Tag()
                            {
                                tag = t.TagId
                            }
                        ).ToList();
                }
            }

            AtriumResult createTheResult()
            {

                // get status to determine result
                var statusResponse = JsonConvert.DeserializeObject<StatusResponse>(response);

                // deserialize based on result
                switch (statusResponse.status.ToUpper())
                {
                    case "ERROR":
                        var errorResponse = JsonConvert.DeserializeObject<CreateOrUpdatePersonErrorResponse>(response);
                        return new AtriumResult()
                        {
                            Status = AtriumResult.AtriumStatus.Error,
                            Messages = new List<string>() { $"Atrium API Message: '{errorResponse.message}'; Atrium API Response code: '{errorResponse.response_code}'" }

                        };
                    case "PARTIAL":
                        var partialResponse = JsonConvert.DeserializeObject<CreateOrUpdatePersonPartialResponse>(response);
                        return new AtriumResult()
                        {
                            Status = AtriumResult.AtriumStatus.Partial,
                            Messages = extractMessages()
                        };
                        List<string> extractMessages()
                        {
                            var messages = new List<string>() { $"Atrium API Message: '{partialResponse.message}'; Atrium API Response code: '{partialResponse.response_code}'" };
                            if (partialResponse.data.processing?.Count > 0)
                                messages.AddRange(partialResponse.data.processing?.Select(p => $"Atrium API Processing Message: '{p}'"));
                            if (partialResponse.data.validation?.Count > 0)
                                messages.AddRange(partialResponse.data.validation?.Select(v => $"Atrium API Validation Message: '{v}'"));
                            return messages;
                        }
                    case "SUCCESS":
                        var successResponse = JsonConvert.DeserializeObject<CreateOrUpdatePersonSuccessResponse>(response);
                        return new AtriumResult()
                        {
                            Status = AtriumResult.AtriumStatus.Success
                        };
                    default:
                        throw new InvalidOperationException("The response returned from Atrium is invalid; expected ERROR, PARTIAL or SUCCESS");
                }
            }
        }

        #region PERSON
        /// <summary>
        /// create a person
        /// </summary>
        /// <param name="request">request</param>
        /// <returns>response</returns>
        public async Task<AtriumResult> CreatePersonAsync(AtriumPerson person)
        {
            return await CreateOrUpdatePersonAsync(CreatePersonUrl, person);
        }

        /// <summary>
        /// retrieve a person from atrium
        /// </summary>
        public async Task<AtriumResult<AtriumPerson>> RetrievePersonAsync(int wuPeopleId, RetrievePersonFlags retrievePersonFlags)
        {
            // create the request
            var request = createRequest();
            var response = await invokeTheApiAsync();
            return createTheResult();

            GetFullPersonRequest createRequest()
            {
                return new GetFullPersonRequest()
                {
                    campus_id = wuPeopleId.ToString(),
                    flags = new GetFullPersonRequest.Flags()
                    {
                        include_accounts = retrievePersonFlags.IncludeAccounts,
                        include_cards = retrievePersonFlags.IncludeCards,
                        include_contact_info = retrievePersonFlags.IncludeContactInfo,
                        include_demographics = retrievePersonFlags.IncludeDemographics,
                        include_labels = retrievePersonFlags.IncludeLabels,
                        include_person = retrievePersonFlags.IncludePerson,
                        include_tags = retrievePersonFlags.IncludeTags,
                        include_transactions = false,
                        include_photo = false,
                    }
                };
            }
            async Task<string> invokeTheApiAsync()
            {
                return await _atriumAPIClient.CallEndpointWithRequestAsync(GetFullPersonUrl, HttpMethod.Post, request);

            }

            AtriumResult<AtriumPerson> createTheResult()
            {

                // get status to determine result
                var statusResponse = JsonConvert.DeserializeObject<StatusResponse>(response);

                // deserialize based on result
                switch (statusResponse.status.ToUpper())
                {
                    case "ERROR":
                        // if DEN201, then the person was not found, return success with null person
                        if (statusResponse.response_code == "DENY201")
                        {
                            return new AtriumResult<AtriumPerson>(null)
                            {
                                Status = AtriumResult.AtriumStatus.Success
                            };
                        }

                        // get status to determine result
                        var getFullPersonErrorResponse = JsonConvert.DeserializeObject<GetFullPersonErrorResponse>(response);
                        return new AtriumResult<AtriumPerson>(null)
                        {
                            Status = AtriumResult.AtriumStatus.Error,
                            Messages = new List<string>() { $"Atrium API Message: '{getFullPersonErrorResponse.message}'; Atrium API Response code: '{getFullPersonErrorResponse.response_code}'" }
                        };
                    case "SUCCESS":
                        var getFullPersonSuccessResponse = JsonConvert.DeserializeObject<GetFullPersonSuccessResponse>(response);
                        return new AtriumResult<AtriumPerson>(createThePerson(getFullPersonSuccessResponse))
                        {
                            Status = AtriumResult.AtriumStatus.Success
                        };
                    default:
                        throw new InvalidOperationException("The response returned from Atrium is invalid; expected ERROR or SUCCESS");
                }

                AtriumPerson createThePerson(GetFullPersonSuccessResponse getFullPersonResponse)
                {
                    return new AtriumPerson(getFullPersonResponse.data.person.identifier)
                    {
                        Information = createPersonInformation(),
                        Labels = createPersonLabels(),
                        Accounts = createPersonAccounts(),
                        Demographics = createPersonDemographics(),
                        Cards = createPersonCards(),
                        Emails = createPersonEmails(),
                        Tags = createPersonTags()
                    };

                    AtriumPersonInformation createPersonInformation()
                    {
                        return new AtriumPersonInformation()
                        {
                            PreferredName = getFullPersonResponse.data.person.preferred_name,
                            FirstName = getFullPersonResponse.data.person.first_name,
                            MiddleInit = getFullPersonResponse.data.person.middle_init,
                            LastName = getFullPersonResponse.data.person.last_name,
                            StatusId = getFullPersonResponse.data.person.status_id,
                            Status = getFullPersonResponse.data.person.status,
                            Timezone = getFullPersonResponse.data.person.timezone,
                            DateOfBirth = getFullPersonResponse.data.person.dob,
                            DeactivationDate = getFullPersonResponse.data.person.deactivation_date,
                            DateOfCardIssuance = getFullPersonResponse.data.person.date_of_card_issuance
                        };
                    }
                    List<AtriumPersonLabel> createPersonLabels()
                    {
                        var atriumPersonLabels = new List<AtriumPersonLabel>();
                        if (getFullPersonResponse.data.labels?.Count > 0)
                            atriumPersonLabels.AddRange(getFullPersonResponse.data.labels.Select(l =>
                            new AtriumPersonLabel()
                            {
                                LabelId = l.id,
                                LabelTypeId = l.type,
                                LabelTypeName = l.type_name,
                                LabelName = l.label_name
                            }));
                        return atriumPersonLabels;
                    }
                    List<AtriumPersonDemographic> createPersonDemographics()
                    {
                        var atriumPersonDemographics = new List<AtriumPersonDemographic>();
                        if (getFullPersonResponse.data.demographics?.Count > 0)
                            atriumPersonDemographics.AddRange(getFullPersonResponse.data.demographics.Select(d =>
                            new AtriumPersonDemographic()
                            {
                                DemographicId = d.demographic,
                                Option = d.option
                            }));
                        return atriumPersonDemographics;
                    }
                    List<AtriumPersonCard> createPersonCards()
                    {
                        var atriumPersonCards = new List<AtriumPersonCard>();
                        if (getFullPersonResponse.data.cards?.Count > 0)
                            atriumPersonCards.AddRange(getFullPersonResponse.data.cards.Select(c =>
                            new AtriumPersonCard()
                            {
                                CardId = c.id,
                                CardTypeId = c.card_type_id,
                                CardTypeType = c.type,
                                CardNumberOrValue = c.number,
                                ExpirationDate = c.expiration_date,
                                CardStatusId = c.status_id,
                                CardStatus = c.status
                            }));
                        return atriumPersonCards;
                    }
                    List<AtriumPersonEmail> createPersonEmails()
                    {
                        var atriumPersonEmails = new List<AtriumPersonEmail>();
                        if (getFullPersonResponse.data.cards?.Count > 0)
                            atriumPersonEmails.AddRange(getFullPersonResponse.data.emails.Select(e =>
                            new AtriumPersonEmail()
                            {
                                TypeId = e.type,
                                TypeName = e.type_name,
                                EmailAddress = e.email_address
                            }));
                        return atriumPersonEmails;
                    }
                    List<AtriumPersonTag> createPersonTags()
                    {
                        var atriumPersonTags = new List<AtriumPersonTag>();
                        if (getFullPersonResponse.data.cards?.Count > 0)
                            atriumPersonTags.AddRange(getFullPersonResponse.data.tags.Select(t =>
                            new AtriumPersonTag()
                            {
                                TagId = t.tag_id
                            }));
                        return atriumPersonTags;
                    }
                    List<AtriumPersonAccount> createPersonAccounts()
                    {
                        var atriumPersonAccounts = new List<AtriumPersonAccount>();
                        if (getFullPersonResponse.data.accounts?.Count > 0)
                            atriumPersonAccounts.AddRange(getFullPersonResponse.data.accounts.Select(a =>
                            new AtriumPersonAccount()
                            {
                                AccountId = a.account_id,
                                AccountDefinitionId = a.account_definition_id,
                                AccountType = a.account_type,
                                Name = a.name,
                                Status = a.status,
                                StatusId = a.status switch { "Active" => 1, "Inactive" => 2, "Suspended" => 3, "Expired" => 4, _ => throw new Exception($"The status of {a.status} is incorrect.") },
                                Currency = a.currency,
                                Balance = a.balance,
                                OnlineCreditLimit = a.online_credit_limit,
                                OfflineCreditLimit = a.offline_credit_limit,
                                ActivationDate = a.activation_date,
                                ExpirationDate = a.expiration_date,
                                LastUsed = a.last_used
                            }));
                        return atriumPersonAccounts;
                    }
                }
            }
        }

        /// <summary>
        /// update a person
        /// </summary>
        public async Task<AtriumResult> UpdatePersonAsync(AtriumPerson person)
        {
            return await CreateOrUpdatePersonAsync(UpdatePersonUrl, person);
        }
        #endregion
        #region TAGS

        /// <summary>
        /// revoke tags from a person
        /// </summary>
        /// <param name="wupeopleid"></param>
        /// <param name="atriumPersonTagsToRevoke"></param>
        /// <returns></returns>
        public async Task<AtriumResult> RevokeTagsAsync(int wupeopleid, List<AtriumPersonTag> atriumPersonTagsToRevoke)
        {
            var request = createTheRequest();
            var response = await invokeTheApiAsync();
            return createTheResult();

            RevokeTagsRequest createTheRequest()
            {
                return new RevokeTagsRequest()
                {
                    campus_id = wupeopleid.ToString(),
                    ids = atriumPersonTagsToRevoke.Select(a => a.TagId).ToList()
                };
            }

            // get the response
            async Task<string> invokeTheApiAsync()
            {
                return await
                    _atriumAPIClient.CallEndpointWithRequestAsync(
                    RevokeTagsUrl,
                    HttpMethod.Post,
                    request);
            }

            AtriumResult createTheResult()
            {

                // get status to determine result
                var revokeTagsRespone = JsonConvert.DeserializeObject<RevokeTagsResponse>(response);

                // deserialize based on result
                switch (revokeTagsRespone.status.ToUpper())
                {
                    case "ERROR":
                        return new AtriumResult()
                        {
                            Status = AtriumResult.AtriumStatus.Error,
                            Messages = new List<string>() { $"Atrium API Message: '{revokeTagsRespone.message}'; Atrium API Response code: '{revokeTagsRespone.response_code}'" }

                        };
                    case "PARTIAL":
                        return new AtriumResult()
                        {
                            Status = AtriumResult.AtriumStatus.Partial,
                            Messages = new List<string>() { $"Atrium API Message: '{revokeTagsRespone.message}'; Atrium API Response code: '{revokeTagsRespone.response_code}'" }

                        };
                    case "SUCCESS":
                        return new AtriumResult()
                        {
                            Status = AtriumResult.AtriumStatus.Success
                        };
                    default:
                        throw new InvalidOperationException("The response returned from Atrium is invalid; expected ERROR, PARTIAL or SUCCESS");
                }

            }
        }
        #endregion
        #region ACCOUNTS

        /// <summary>
        /// assign accounts to a person
        /// </summary>
        public async Task<AtriumResult> AssignAccountsAsync(int wupeopleId, List<AtriumPersonAccount> atriumPersonAccounts)
        {
            var request = createTheRequest();
            var response = await invokeTheApiAsync();
            return createTheResult();

            AssignAccountRequest createTheRequest()
            {
                return new AssignAccountRequest()
                {
                    campus_id = wupeopleId.ToString(),
                    accounts = atriumPersonAccounts.Select(a =>
                    new AssignAccountRequest.Account()
                    {
                        account_definition_id = a.AccountDefinitionId,
                        amount = a.Balance,
                        credit_limit = a.OnlineCreditLimit,
                        activation_date = a.ActivationDate,
                        expiration_date = a.ExpirationDate
                    }).ToList()
                };
            }

            // get the response
            async Task<string> invokeTheApiAsync()
            {
                return await
                    _atriumAPIClient.CallEndpointWithRequestAsync(
                    AssignAccountsUrl,
                    HttpMethod.Post,
                    request);
            }

            AtriumResult createTheResult()
            {

                // get status to determine result
                var assignAccountResponse = JsonConvert.DeserializeObject<AssignAccountResponse>(response);

                // deserialize based on result
                switch (assignAccountResponse.status.ToUpper())
                {
                    case "ERROR":
                        return new AtriumResult()
                        {
                            Status = AtriumResult.AtriumStatus.Error,
                            Messages = new List<string>() { $"Atrium API Message: '{assignAccountResponse.message}'; Atrium API Response code: '{assignAccountResponse.response_code}'" }

                        };
                    case "PARTIAL":
                        return new AtriumResult()
                        {
                            Status = AtriumResult.AtriumStatus.Partial,
                            Messages = new List<string>() { $"Atrium API Message: '{assignAccountResponse.message}'; Atrium API Response code: '{assignAccountResponse.response_code}'" }

                        };
                    case "SUCCESS":
                        return new AtriumResult()
                        {
                            Status = AtriumResult.AtriumStatus.Success
                        };
                    default:
                        throw new InvalidOperationException("The response returned from Atrium is invalid; expected ERROR or SUCCESS");
                }
            }
        }


        /// <summary>
        /// Update accounts to a person
        /// </summary>
        public async Task<AtriumResult> UpdateAccountsAsync(int wupeopleId, List<AtriumPersonAccount> atriumPersonAccounts)
        {
            var request = createTheRequest();
            var response = await invokeTheApiAsync();
            return createTheResult();

            UpdateAccountsRequest createTheRequest()
            {
                return new UpdateAccountsRequest()
                {
                    campus_id = wupeopleId.ToString(),
                    accounts = atriumPersonAccounts.Select(a =>
                    new UpdateAccountsRequest.Account()
                    {
                        status = a.StatusId,
                        account_definition_id = a.AccountDefinitionId,
                        activation_date = a.ActivationDate,
                        expiration_date = a.ExpirationDate
                    }).ToList()
                };
            }

            // get the response
            async Task<string> invokeTheApiAsync()
            {
                return await
                    _atriumAPIClient.CallEndpointWithRequestAsync(
                    UpdateAccountsUrl,
                    HttpMethod.Post,
                    request);
            }

            AtriumResult createTheResult()
            {

                // get status to determine result
                var updateAccountsResponse = JsonConvert.DeserializeObject<UpdateAccountsResponse>(response);

                // deserialize based on result
                switch (updateAccountsResponse.status.ToUpper())
                {
                    case "ERROR":
                        return new AtriumResult()
                        {
                            Status = AtriumResult.AtriumStatus.Error,
                            Messages = new List<string>() { $"Atrium API Message: '{updateAccountsResponse.message}'; Atrium API Response code: '{updateAccountsResponse.response_code}'" }

                        };
                    case "PARTIAL":
                        return new AtriumResult()
                        {
                            Status = AtriumResult.AtriumStatus.Partial,
                            Messages = new List<string>() { $"Atrium API Message: '{updateAccountsResponse.message}'; Atrium API Response code: '{updateAccountsResponse.response_code}'" }

                        };
                    case "SUCCESS":
                        return new AtriumResult()
                        {
                            Status = AtriumResult.AtriumStatus.Success
                        };
                    default:
                        throw new InvalidOperationException("The response returned from Atrium is invalid; expected ERROR or SUCCESS");
                }
            }
        }
        #endregion
    }
}
