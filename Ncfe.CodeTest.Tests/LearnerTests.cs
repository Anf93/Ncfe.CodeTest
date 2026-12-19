using Microsoft.VisualStudio.TestTools.UnitTesting;
using Ncfe.CodeTest;

namespace Ncfe.CodeTest.Tests
{
    [TestClass]
    public class LearnerTests
    {
        
        [TestMethod]
        public void GetLearner_WhenLearnerIsArchived_ReturnsArchivedServiceResponse()
        {
            var expectedLearner = new Learner
            {
                Id = 42,
                Name = "Mocked learner"
            };
            var archivedDataService = new MockArchivedDataService(expectedLearner);
            var service = new LearnerService(archivedDataService, new FailoverService());

            var learner = service.GetLearner(42, true);

            Assert.AreSame(expectedLearner, learner);
        }


        [TestMethod]
        public void GetLearner_WhenLearnerIsArchivedAndArchivedServiceReturnsNull_ReturnsNull()
        {
            var archivedDataService = new MockArchivedDataService(null);
            var service = new LearnerService(archivedDataService, new FailoverService());
            var learner = service.GetLearner(42, true);
            Assert.IsNull(learner);
        }

        [TestMethod]
        public void GetLearner_WhenLearnerIsNotArchivedAndArchivedServiceReturnsNull_ReturnsNull()
        {
            var archivedDataService = new MockArchivedDataService(null);
            var service = new LearnerService(archivedDataService, new FailoverService());
            var learner = service.GetLearner(42, false);
            Assert.IsNull(learner);
        }

        [TestMethod]
        public void GetLearner_WhenLearnerIsArchivedAndArchivedServiceReturnsNullAndFailoverReturnsNull_ReturnsNull()
        {
            var archivedDataService = new MockArchivedDataService(null);
            var failoverService = new MockFailoverService(null, true, true);
            var service = new LearnerService(archivedDataService, failoverService);
            var learner = service.GetLearner(42, true);
            Assert.IsNull(learner);
        }

        [TestMethod]
        public void GetLearner_WhenLearnerIsNotArchivedAndArchivedServiceReturnsNullAndFailoverReturnsNull_ReturnsNull()
        {
            var archivedDataService = new MockArchivedDataService(null);
            var failoverService = new MockFailoverService(null, true, false);
            var service = new LearnerService(archivedDataService, failoverService);
            var learner = service.GetLearner(42, false);
            Assert.IsNull(learner);
        }

         [TestMethod]
        public void GetLearner_WhenLearnerIsNotArchivedAndArchivedServiceReturnsNullAndFailoverReturnsLearner_ReturnsLearner()
        {
            var expectedLearner = new Learner
            {
                Id = 42,
                Name = "Mocked learner"
            };
            var archivedDataService = new MockArchivedDataService(null);
            var failoverService = new MockFailoverService(expectedLearner, true, false);
            var service = new LearnerService(archivedDataService, failoverService);
            var learner = service.GetLearner(42, false);
            Assert.AreSame(expectedLearner, learner);
        }

        private sealed class MockArchivedDataService : IArchivedDataService
        {
            private readonly Learner learner;

            public MockArchivedDataService(Learner learner)
            {
                this.learner = learner;
            }


            public Learner GetArchivedLearner(int learnerId)
            {
                return learner;
            }
        }

        private sealed class MockFailoverService : IFailoverService
        {
            private readonly Learner learner;
            private readonly bool shouldUseFailover;
            private readonly bool isArchived;

            public MockFailoverService(Learner learner, bool shouldUseFailover, bool isArchived)
            {
                this.learner = learner;
                this.isArchived = isArchived;
                this.shouldUseFailover = shouldUseFailover;
            }

            public bool ShouldUseFailoverDataAccess()
            {
                return shouldUseFailover;
            }

            public LearnerResponse GetLearnerById(int learnerId)
            {
                return new LearnerResponse
                {
                    Learner = this.learner,
                    IsArchived = this.isArchived
                };
            }

            public void LogFailedRequest()
            {
                // Do nothing
            }
        }
    }

   
}
