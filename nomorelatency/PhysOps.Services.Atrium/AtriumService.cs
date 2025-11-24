using EA.Atrium.Model.Person;
using EA.Atrium.Services.Person;
using PhysOps.Data.BadgeMasterSource;

namespace PhysOps.Services.Atrium
{
    /// <summary>
    /// implementation of atrium service
    /// </summary>
    public class AtriumService : IAtriumService
    {
        private readonly IAtriumPersonService _atriumPersonService;
        private readonly BadgeMasterSourceContext _badgeMasterSourceContext;

        public AtriumService( IAtriumPersonService atriumPersonService, BadgeMasterSourceContext badgeMasterSourceContext)
        {
            _atriumPersonService = atriumPersonService;
            _badgeMasterSourceContext = badgeMasterSourceContext;
        }


        /// <summary>
        /// update person in atrium
        /// </summary>
        public async Task UpdatePerson(int wuPeopleId)
        {
            // extract person from badgemaster (source)
            var person =
                _badgeMasterSourceContext.Source
                    .Where(p => p.WuPeopleId == wuPeopleId)
                    .FirstOrDefault()
                    ?? throw new Exception($"Failed to retrieve person '{wuPeopleId}' from source badgemaster table.");

            // tranform magnetic card swipe
            var dynamicId = $"{person.LostCardCode:00}{person.CardId}";

            // retrieve existing atrium values
            (var atriumPerson, var wasFound) = await RetrieveOrCreatePersonAsync(wuPeopleId);
            if (!wasFound) throw new Exception($"The person with wuPeopleId of '{wuPeopleId}' was not found in Atrium");

            // update card
            SetCard(atriumPerson, 4 /* _processDataConfiguration.MagstripeIdentityCardTypeId */, dynamicId);

            // save back
            atriumPerson.Tags.Clear(); // must remove tags first...so silly
            await _atriumPersonService.UpdatePersonAsync(atriumPerson);

        }

        /// <summary>
        /// retrieve existing person from atrium or create them if not found
        /// </summary>
        private async Task<(AtriumPerson, bool)> RetrieveOrCreatePersonAsync(int wupeopleId)
        {
            var atriumResult =
                await _atriumPersonService.RetrievePersonAsync(
                    wupeopleId,
                    new RetrievePersonFlags()
                    {
                        IncludePerson = true,
                        IncludeAccounts = true,
                        IncludeCards = true,
                        IncludeContactInfo = true,
                        IncludeDemographics = true,
                        IncludeLabels = true,
                        IncludeTags = true
                    });
            return (atriumResult.IsSuccess, atriumResult.Result) switch
            {
                (true, not null) => (atriumResult.Result, true), // found
                (true, null) => (new AtriumPerson(wupeopleId), false), // not found
                (false, _) => throw new Exception($"Failed to retrieve person from atrium: {atriumResult.Messages[0]}")
            };
        }


        /// <summary>
        /// set a card
        /// </summary>
        /// <remarks>
        /// creates the card if it doesn't exist and a card number or value was provided
        /// updates the card if it exists and the card number or value was provided
        /// removes the card if it exists and the card number or value was not provided
        /// </remarks>
        private void SetCard(AtriumPerson atriumPerson, int cardTypeId, string cardNumberOrValue = null)
        {

            var card = atriumPerson.Cards.Where(c => c.CardTypeId == cardTypeId).FirstOrDefault();
            _ = (!string.IsNullOrEmpty(cardNumberOrValue?.Trim()), card) switch
            {
                (true, null) => createCard(),
                (true, not null) => updateCard(),
                (false, not null) => deleteCard(),
                (false, null) => null
            };
            AtriumPersonCard createCard()
            {
                card = new AtriumPersonCard()
                {
                    CardTypeId = cardTypeId
                };
                atriumPerson.Cards.Add(card);
                return updateCard();
            }
            AtriumPersonCard updateCard()
            {
                card.CardStatusId = 1; // _processDataConfiguration.CardActiveStatusId;
                card.CardNumberOrValue = cardNumberOrValue;
                return card;
            }
            AtriumPersonCard deleteCard()
            {
                atriumPerson.Cards.Remove(card);
                return null;
            }
        }


    }
}
