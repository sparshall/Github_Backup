namespace sispeopletoatrium.Configuration
{
    public class ProcessDataConfiguration
    {
        public int SisDeltaPopulationPageSize { get; set; }
        public int IntWorkingSetPageSize { get; set; }

        public int MagstripeIdentityCardTypeId { get; set; }
        public int EmailIdentityCardTypeId { get; set; }
        public int WuPeopleIdCardTypeId { get; set; }

        public int PersonActiveStatusId { get; set; }
        public int PersonInactiveStatusId { get; set; }

        public int CardActiveStatusId { get; set; }
        public int CardInactiveStatusId { get; set; }
        public int EmailTypeId { get; set; }
        public int StudentIdLabelId { get; set; }

        public int PersonTypeDemographicId { get; set; }
        public int PersonTypeStudentDemographicOptionId { get; set; }
        public int PersonTypeWorkerDemographicOptionId { get; set; }

        public int CampusDemographicDemographicId { get; set; }

        public int ResidentAdvisorTagId { get; set; }
        public int GraduatingSeniorTagId { get; set; }

        public int WorkerIdLabelId { get; set; }

        public int WorkerPayrollCycleDemographicId { get; set; }
        public int WorkerPayrollCycleBiWeeklyDemographicOptionId { get; set; }
        public int WorkerPayrollCycleMonthlyDemographicOptionId { get; set; }

        public int WorkerEmployeeStatusDemographicId { get; set; }
        public int WorkerActiveEmployeeDemographicOptionId { get; set; }
        public int WorkerOnLeaveEmployeeDemographicOptionId { get; set; }
        public int WorkerTerminatedEmployeeDemographicOptionId { get; set; }
        public int WorkerRetiredEmployeeDemographicOptionId { get; set; }
        public int WorkerInactiveEmployeeDemographicOptionId { get; set; }

        public int BearbucksAccountDefinitionId { get; set; }
        public int BearbucksChargeToStudentAccountAccountDefinitionId { get; set; }
        public int AccountActiveStatusId { get; set; }
        public int AccountInactiveStatusId { get; set; }

        public int WorkerPayrollDeductAllowedTagId { get; set; }


    }
}
