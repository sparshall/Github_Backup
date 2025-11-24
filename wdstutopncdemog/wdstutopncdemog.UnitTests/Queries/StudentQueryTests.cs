using EA.Mulesoft.Models.Domain;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using wdstutopncdemog.Data;
using wdstutopncdemog.Models;
using wdstutopncdemog.Queries;

namespace wdstutopncdemog.UnitTests.Queries
{
    public class StudentQueryTests
    {
        IntDbContext _intDbContext = new IntDbContext(new DbContextOptionsBuilder<IntDbContext>().UseInMemoryDatabase("StudentQueryTests").Options);

        StudentQuery _studentQuery;

        public StudentQueryTests()
        {
            InitializeDatabase();

            _studentQuery = new StudentQuery(_intDbContext);
        }

        void InitializeDatabase()
        {
            if (_intDbContext.Database.IsInMemory())
                _intDbContext.Database.EnsureDeleted();
            else
                throw new Exception("Test database is not in memory!");
        }

        [Fact]
        public async Task HasAny_ReturnsTrueIfWdPncStudentIsInTheStudentsTable()
        {
            var expectedStudentId = "123";
            AddStudent(expectedStudentId);
            AddFilteredStudent(expectedStudentId);


            var result = await _studentQuery.HasAny(skip: 0, take: 1);


            Assert.True(result);
        }

        [Fact]
        public async Task HasAny_ReturnsFalseIfNoStudentsAreAvailable()
        {
            var result = await _studentQuery.HasAny(skip: 0, take: 1);

            Assert.False(result);
        }

        [Fact]
        public async Task HasAny_ReturnsFalseIfWdPncStudentIsNotFoundInStudentsDatabase()
        {
            var expectedStudentId = "123";
            AddFilteredStudent(expectedStudentId);


            var result = await _studentQuery.HasAny(skip: 0, take: 1);


            Assert.False(result);
        }

        [Fact]
        public async Task HasAny_ReturnsFalseIfNoMoreStudentsAreAvailable()
        {
            var expectedStudentId = "123";
            AddStudent(expectedStudentId);
            AddFilteredStudent(expectedStudentId);


            var result = await _studentQuery.HasAny(skip: 1, take: 1);


            Assert.False(result);
        }

        [Fact]
        public async Task HasAny_UsesCacheForSubsequentWdPncStudentLookups()
        {
            var expectedStudentId = "123";
            AddStudent(expectedStudentId);
            AddFilteredStudent(expectedStudentId);


            var _ = await _studentQuery.HasAny(skip: 0, take: 1);

            _intDbContext.WdPncFilteredStudents.RemoveRange(_intDbContext.WdPncFilteredStudents);
            _intDbContext.SaveChanges();

            var secondResultUsingCachedPncFilteredStudents = await _studentQuery.HasAny(skip: 0, take: 1);


            Assert.True(secondResultUsingCachedPncFilteredStudents);
        }

        [Fact]
        public async Task Get_ReturnsRecordsForStudentsMatchingWdPncFilteredStudentsTable()
        {
            var expectedStudentId = "123";
            AddStudent(expectedStudentId);
            AddFilteredStudent(expectedStudentId); 


            var result = await _studentQuery.Get(skip: 0, take: 1);


            Assert.Single(result);
            Assert.Equal(expectedStudentId, result.First().StudentId);
        }

        [Fact]
        public async Task Get_CanReturnMultipleStudents()
        {
            var expectedStudentId1 = "123";
            AddStudent(expectedStudentId1);
            AddFilteredStudent(expectedStudentId1);

            var expectedStudentId2 = "456";
            AddStudent(expectedStudentId2);
            AddFilteredStudent(expectedStudentId2);


            var result = await _studentQuery.Get(skip: 0, take: 2);


            Assert.True(result.Count() == 2);
            Assert.Contains(result, s => s.StudentId == expectedStudentId1);
            Assert.Contains(result, s => s.StudentId == expectedStudentId2);
        }

        [Fact]
        public async Task Get_ReturnsStudentsOrderedByTheirStudentId()
        {
            var expectedStudentId1 = "9";
            AddStudent(expectedStudentId1);
            AddFilteredStudent(expectedStudentId1);

            var expectedStudentId2 = "4";
            AddStudent(expectedStudentId2);
            AddFilteredStudent(expectedStudentId2);
        
        
            var result = await _studentQuery.Get(skip: 0, take: 2);


            Assert.Equal(expectedStudentId2, result.First().StudentId);
            Assert.Equal(expectedStudentId1, result.Last().StudentId);
        }

        [Fact]
        public async Task Get_ReturnsEmptyListIfNoMoreStudentsAvailable() 
        {
            var expectedStudentId = "123";
            AddStudent(expectedStudentId);
            AddFilteredStudent(expectedStudentId);


            var result = await _studentQuery.Get(skip: 1, take: 1);


            Assert.Empty(result);
        }

        [Fact]
        public async Task Get_ReturnsEmptyListIfNoStudentsAreInDatabase() 
        {
            var result = await _studentQuery.Get(skip: 0, take: 1);
         
            Assert.Empty(result);
        }

        [Fact]
        public async Task Get_ExceptionsAreRethrown() 
        {
            _intDbContext.StudentsV2 = null;

            await Assert.ThrowsAnyAsync<ArgumentException>(() => _studentQuery.Get(skip: 0, take: 1));
        }

        [Fact]
        public async Task Get_UsesCachedStudentIdsForSubsequentLookups()
        {
            var expectedStudentId = "123";
            AddStudent(expectedStudentId);
            AddFilteredStudent(expectedStudentId);


            var _ = await _studentQuery.Get(skip: 0, take: 1);

            _intDbContext.WdPncFilteredStudents.RemoveRange(_intDbContext.WdPncFilteredStudents);
            _intDbContext.SaveChanges();

            var secondResultUsingCachedPncFilteredStudents = await _studentQuery.Get(skip: 0, take: 1);


            Assert.Single(secondResultUsingCachedPncFilteredStudents);
        }


        #region Helpers

        private void AddFilteredStudent(string expectedStudentId)
        {
            var filteredStudent = new WdPncFilteredStudent() { StudentId = expectedStudentId };
            _intDbContext.WdPncFilteredStudents.Add(filteredStudent);
            _intDbContext.SaveChanges();
        }

        private void AddStudent(string expectedStudentId)
        {
            var student = new StudentV2() { StudentId = expectedStudentId };
            _intDbContext.StudentsV2.Add(student);
            _intDbContext.SaveChanges();
        }

        #endregion Helpers
    }
}
