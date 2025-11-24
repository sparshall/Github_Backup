using EA.PMWeb.Core.Models.ApPayments.svc;
using EA.PMWeb.Core.Models.Commitments.svc;
using EA.PMWeb.Core.Models.JournalEntries.svc;
using EA.PMWeb.Core.ViewModels.Commitments.svc;
using EA.PMWeb.Models.MiscellaneousInvoices.svc;
using EA.PMWeb.Models.ProgressInvoices.svc;
using EA.PMWeb.ViewModels.MiscellaneousInvoices.svc;
using EA.PMWeb.ViewModels.ProgressInvoices.svc;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using Xunit;

namespace EA.PMWeb.Core.Tests
{
    public class PMWebModelTests
    {
        [Fact]
        public void JournalEntryDetails_ViewModels_No_Longer_Have_Floats()
        {
            PropertyInfo[] jeDetails = typeof(Journalentrydetailinfo).GetProperties();
            foreach (PropertyInfo p in jeDetails)
                Assert.True(p.GetType() != typeof(float));
        }

        [Fact]
        public void JournalEntry_ViewModels_No_Longer_Have_Floats()
        {
            PropertyInfo[] journal = typeof(JournalEntry).GetProperties();
            foreach (PropertyInfo p in journal)
                Assert.True(p.GetType() != typeof(float));
        }

        [Fact]
        public void APPaymentDetail_ViewModels_No_Longer_Have_Floats()
        {
            PropertyInfo[] paymentDetail = typeof(APPaymentDetail).GetProperties();
            foreach (PropertyInfo p in paymentDetail)
                Assert.True(p.GetType() != typeof(float));
        }

        [Fact]
        public void APPayment_ViewModels_No_Longer_Have_Floats()
        {
            PropertyInfo[] payment = typeof(APPayment).GetProperties();
            foreach (PropertyInfo p in payment)
                Assert.True(p.GetType() != typeof(float));
        }

        [Fact]
        public void CommitmentModels_ViewModels_No_Longer_Have_Floats()
        {
            PropertyInfo[] coInfo = typeof(CommitmentCOInfo).GetProperties();
            foreach (PropertyInfo p in coInfo)
                Assert.True(p.GetType() != typeof(float));

            PropertyInfo[] coInfoDetail = typeof(CommitmentCODetailInfo).GetProperties();
            foreach (PropertyInfo p in coInfoDetail)
                Assert.True(p.GetType() != typeof(float));

            PropertyInfo[] coInfoVM = typeof(CommitmentCOInfoViewModel).GetProperties();
            foreach (PropertyInfo p in coInfo)
                Assert.True(p.GetType() != typeof(float));

            PropertyInfo[] coInfoDetailVM = typeof(CommitmentCODetailInfoViewModel).GetProperties();
            foreach (PropertyInfo p in coInfoDetailVM)
                Assert.True(p.GetType() != typeof(float));

            PropertyInfo[] comInfo = typeof(CommitmentCOInfo).GetProperties();
            foreach (PropertyInfo p in comInfo)
                Assert.True(p.GetType() != typeof(float));

            PropertyInfo[] comInfoDetail = typeof(CommitmentCODetailInfo).GetProperties();
            foreach (PropertyInfo p in comInfoDetail)
                Assert.True(p.GetType() != typeof(float));

            PropertyInfo[] comInfoVM = typeof(CommitmentCOInfoViewModel).GetProperties();
            foreach (PropertyInfo p in comInfo)
                Assert.True(p.GetType() != typeof(float));

            PropertyInfo[] comInfoDetailVM = typeof(CommitmentCODetailInfoViewModel).GetProperties();
            foreach (PropertyInfo p in comInfoDetailVM)
                Assert.True(p.GetType() != typeof(float));
        }
        [Fact]
        public void MiscellaneousInvoiceModels_And_ViewModels_No_Longer_Have_Floats()
        {
            PropertyInfo[] miscInv = typeof(MiscellaneousInvoice).GetProperties();
            foreach (PropertyInfo p in miscInv)
                Assert.True(p.GetType() != typeof(float));

            PropertyInfo[] miscInvDetail = typeof(MiscellaneousInvoiceDetail).GetProperties();
            foreach (PropertyInfo p in miscInvDetail)
                Assert.True(p.GetType() != typeof(float));

            PropertyInfo[] miscInfoVM = typeof(MiscellaneousInvoiceViewModel).GetProperties();
            foreach (PropertyInfo p in miscInfoVM)
                Assert.True(p.GetType() != typeof(float));

            PropertyInfo[] miscInfoDetailVM = typeof(MiscellaneousInvoiceDetailViewModel).GetProperties();
            foreach (PropertyInfo p in miscInfoDetailVM)
                Assert.True(p.GetType() != typeof(float));
        }
        [Fact]
        public void ProgressInvoiceModels_And_ViewModels_No_Longer_Have_Floats()
        {
            PropertyInfo[] progressInv = typeof(ProgressInvoice).GetProperties();
            foreach (PropertyInfo p in progressInv)
                Assert.True(p.GetType() != typeof(float));

            PropertyInfo[] progressInvDetail = typeof(ProgressInvoiceDetail).GetProperties();
            foreach (PropertyInfo p in progressInvDetail)
                Assert.True(p.GetType() != typeof(float));

            PropertyInfo[] progressInfoVM = typeof(ProgressInvoiceViewModel).GetProperties();
            foreach (PropertyInfo p in progressInfoVM)
                Assert.True(p.GetType() != typeof(float));

            PropertyInfo[] progressInfoDetailVM = typeof(ProgressInvoiceDetailViewModel).GetProperties();
            foreach (PropertyInfo p in progressInfoDetailVM)
                Assert.True(p.GetType() != typeof(float));
        }

    }
}
