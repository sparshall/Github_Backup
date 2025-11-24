using cardprodqueuetosisbmtable.Data;
using cardprodqueuetosisbmtable.Models;
using Microsoft.EntityFrameworkCore;

namespace cardprodqueuetosisbmtable.Services
{
    public class BadgeMasterReplicationService : IBadgeMasterReplicationService
    {
        private readonly BadgeMasterSourceContext _badgeMasterSourceContext;
        private readonly StudentInfoContext _badgeMasterReplicaContext;

        public BadgeMasterReplicationService(
            BadgeMasterSourceContext badgeMasterSourceContext,
            StudentInfoContext badgeMasterReplicaContext
            )
        {
            _badgeMasterSourceContext = badgeMasterSourceContext;
            _badgeMasterReplicaContext = badgeMasterReplicaContext;
        }


        /// <summary>
        /// replicate a badgemaster row
        /// </summary>
        /// <param name="cardId"></param>
        public async Task ReplicateBadgeMasterAsync(string cardId)
        {
            if (string.IsNullOrEmpty(cardId.Trim())) throw new ArgumentNullException(nameof(cardId));

            await _badgeMasterReplicaContext.Database.OpenConnectionAsync();
            try
            {
                // query required source badgemaster entry
                var badgeMasterSource =
                    await queryBadgeMasterSourceAsync()
                    ?? throw new Exception($"expected badgemaster entry not found; cardId = {cardId}");

                // query optional badgemaster replica
                var badgeMasterReplica = await queryBadgeMasterReplicaAsync();

                // create if not found, update otherwise
                badgeMasterReplica =
                    badgeMasterReplica switch
                    {
                        null => await createBadgeMasterReplicaAsync(badgeMasterSource),
                        not null => updateBadgeMasterReplica(badgeMasterReplica, badgeMasterSource)
                    };

                // save the changes
                await _badgeMasterReplicaContext.SaveChangesAsync();
            }
            finally
            {
                await _badgeMasterReplicaContext.Database.CloseConnectionAsync();
            }
            return;

            // query the source badgemaster entry
            async Task<BadgeMasterSource?> queryBadgeMasterSourceAsync()
            {
                await _badgeMasterSourceContext.Database.OpenConnectionAsync();
                try
                {
                    var query = _badgeMasterSourceContext
                        .Source
                        .Where(s => s.CardId == cardId)
                        .AsNoTracking();
                    return await query.FirstOrDefaultAsync<BadgeMasterSource>();
                }
                finally
                {
                    await _badgeMasterSourceContext.Database.CloseConnectionAsync();
                }
            }

            // query the replica badgemaster entry
            async Task<BadgeMasterReplica?> queryBadgeMasterReplicaAsync()
            {
                var query = _badgeMasterReplicaContext
                    .Replica
                    .Where(s => s.CardId == cardId);
                return await query.FirstOrDefaultAsync<BadgeMasterReplica>();
            }

            // create new
            async Task<BadgeMasterReplica> createBadgeMasterReplicaAsync(BadgeMasterSource badgeMasterSource)
            {
                var badgeMasterReplica =
                    updateBadgeMasterReplica(
                        new BadgeMasterReplica()
                        {
                            IdentNo = badgeMasterSource.IdentNo,
                            CardId = badgeMasterSource.CardId
                        },
                        badgeMasterSource
                    );
                await _badgeMasterReplicaContext.AddAsync(badgeMasterReplica);
                return badgeMasterReplica;
            }

            // upate existing (or populate new if called by createBadgeMasterReplica)
            BadgeMasterReplica updateBadgeMasterReplica(BadgeMasterReplica badgeMasterReplica, BadgeMasterSource badgeMasterSource)
            {

                badgeMasterReplica.LastName = badgeMasterSource.LastName;
                badgeMasterReplica.FirstName = badgeMasterSource.FirstName;
                badgeMasterReplica.Title = badgeMasterSource.Title;
                badgeMasterReplica.CardType = badgeMasterSource.CardType;
                badgeMasterReplica.CardStatus = badgeMasterSource.CardStatus;
                badgeMasterReplica.LostCardCode = badgeMasterSource.LostCardCode;
                badgeMasterReplica.LCCChangeDate = badgeMasterSource.LCCChangeDate;
                badgeMasterReplica.RecordCreateDate = badgeMasterSource.RecordCreateDate;
                badgeMasterReplica.BatchMaintDate = badgeMasterSource.BatchMaintDate;
                badgeMasterReplica.OnLineMaintDate = badgeMasterSource.OnLineMaintDate;
                badgeMasterReplica.ChangedBy = badgeMasterSource.ChangedBy;
                badgeMasterReplica.CardCreateDate = badgeMasterSource.CardCreateDate;
                badgeMasterReplica.ExpirationDate = badgeMasterSource.ExpirationDate;
                badgeMasterReplica.OriginalStudentId = badgeMasterSource.OriginalStudentId;
                badgeMasterReplica.TypeStudent = badgeMasterSource.TypeStudent;
                badgeMasterReplica.StudentId = badgeMasterSource.StudentId;
                badgeMasterReplica.StudentStatus = badgeMasterSource.StudentStatus;
                badgeMasterReplica.StudentPrimeDiv = badgeMasterSource.StudentPrimeDiv;
                badgeMasterReplica.TypeEmployee = badgeMasterSource.TypeEmployee;
                badgeMasterReplica.EmployeeStatus = badgeMasterSource.EmployeeStatus;
                badgeMasterReplica.FacultyStaffDept = badgeMasterSource.FacultyStaffDept;
                badgeMasterReplica.Affiliation = badgeMasterSource.Affiliation;
                badgeMasterReplica.PictureFileName = badgeMasterSource.PictureFileName;
                badgeMasterReplica.Flag1 = badgeMasterSource.Flag1;
                badgeMasterReplica.Flag2 = badgeMasterSource.Flag2;
                badgeMasterReplica.Flag3 = badgeMasterSource.Flag3;
                badgeMasterReplica.EmpID = badgeMasterSource.EmpID;
                badgeMasterReplica.IDonCard = badgeMasterSource.IDonCard;
                badgeMasterReplica.LCConCard = badgeMasterSource.LCConCard;
                badgeMasterReplica.PrimaryRole = badgeMasterSource.PrimaryRole;
                badgeMasterReplica.NationalID = badgeMasterSource.NationalID;
                badgeMasterReplica.BadgeMasterID = badgeMasterSource.BadgeMasterID;
                badgeMasterReplica.UsingBMID = badgeMasterSource.UsingBMID;
                badgeMasterReplica.CardIDChangeDt = badgeMasterSource.CardIDChangeDt;
                badgeMasterReplica.NameChangeDt = badgeMasterSource.NameChangeDt;
                badgeMasterReplica.ADISIDChangeDt = badgeMasterSource.ADISIDChangeDt;
                badgeMasterReplica.EmpIDChangeDt = badgeMasterSource.EmpIDChangeDt;
                badgeMasterReplica.StudentIdChangeDt = badgeMasterSource.StudentIdChangeDt;
                badgeMasterReplica.BMSyncDate = badgeMasterSource.BMSyncDate;
//                badgeMasterReplica.BMSyncStatus = badgeMasterSource.BMSyncStatus; // don't confuse ccure
                badgeMasterReplica.BMObsolete = badgeMasterSource.BMObsolete;
                badgeMasterReplica.BMCardSource = badgeMasterSource.BMCardSource;
                badgeMasterReplica.IDAChangeDt = badgeMasterSource.IDAChangeDt;
                badgeMasterReplica.IDAChangeUID = badgeMasterSource.IDAChangeUID;
                badgeMasterReplica.ADISID = badgeMasterSource.ADISID;
                badgeMasterReplica.AltFirstName = badgeMasterSource.AltFirstName;
                badgeMasterReplica.AltMiddleName = badgeMasterSource.AltMiddleName;
                badgeMasterReplica.ADISRelation = badgeMasterSource.ADISRelation;
                badgeMasterReplica.MedRecordId = badgeMasterSource.MedRecordId;
                badgeMasterReplica.BMCardSourceOverride = badgeMasterSource.BMCardSourceOverride;
                badgeMasterReplica.BMCardSourceChangeDt = badgeMasterSource.BMCardSourceChangeDt;
                badgeMasterReplica.EliotFormattedName = badgeMasterSource.EliotFormattedName;
                badgeMasterReplica.EliotFormattedNameChangeDt = badgeMasterSource.EliotFormattedNameChangeDt;
                badgeMasterReplica.Organization = badgeMasterSource.Organization;
                badgeMasterReplica.Telephone = badgeMasterSource.Telephone;
                badgeMasterReplica.RequestorLastName = badgeMasterSource.RequestorLastName;
                badgeMasterReplica.RequestorFirstName = badgeMasterSource.RequestorFirstName;
                badgeMasterReplica.RequestorOrganization = badgeMasterSource.RequestorOrganization;
                badgeMasterReplica.RequestorTelephone = badgeMasterSource.RequestorTelephone;
                badgeMasterReplica.AccessRequested = badgeMasterSource.AccessRequested;
                badgeMasterReplica.ExpirationChangeDt = badgeMasterSource.ExpirationChangeDt;
                badgeMasterReplica.OrganizationChangeDt = badgeMasterSource.OrganizationChangeDt;
                badgeMasterReplica.FirstNamePrefSub = badgeMasterSource.FirstNamePrefSub;
                badgeMasterReplica.FullNameofRecord = badgeMasterSource.FullNameofRecord;
                badgeMasterReplica.MedicalBadgeNumber = badgeMasterSource.MedicalBadgeNumber;
                badgeMasterReplica.MedicalIssueCount = badgeMasterSource.MedicalIssueCount;
                badgeMasterReplica.MedicalBadgeEnabled = badgeMasterSource.MedicalBadgeEnabled;
                badgeMasterReplica.MedicalLastChangedDate = badgeMasterSource.MedicalLastChangedDate;
                badgeMasterReplica.UNCPictureFileName = badgeMasterSource.UNCPictureFileName;
                badgeMasterReplica.CloudCardDownloadDt = badgeMasterSource.CloudCardDownloadDt;
                return badgeMasterReplica;
            }
        }
    }
}
