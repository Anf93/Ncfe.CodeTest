using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ncfe.CodeTest
{
    public class LearnerService
    {
        private readonly IArchivedDataService archivedDataService;
        private readonly IFailoverService failoverService;

        public LearnerService() : this(new ArchivedDataService(), new FailoverService())
        {
        }

        public LearnerService(IArchivedDataService archivedDataService, IFailoverService failoverService)
        {
            this.archivedDataService = archivedDataService ?? throw new ArgumentNullException(nameof(archivedDataService));
            this.failoverService = failoverService ?? throw new ArgumentNullException(nameof(failoverService));
        }

        public Learner GetLearner(int learnerId, bool isLearnerArchived)
        {
            Learner leaner = null;
            bool triedArchivedService = false;

            if (isLearnerArchived)
            {
                leaner = archivedDataService.GetArchivedLearner(learnerId);
                triedArchivedService = true;
            }

            if (leaner == null)
            {
                LearnerResponse learnerResponse = null;
                if (failoverService.ShouldUseFailoverDataAccess())
                {
                    learnerResponse = failoverService.GetLearnerById(learnerId);
                }
                else
                {
                    var dataAccess = new LearnerDataAccess();
                    learnerResponse = dataAccess.LoadLearner(learnerId);
                }

                if (learnerResponse.IsArchived && !triedArchivedService)
                {
                    leaner = archivedDataService.GetArchivedLearner(learnerId);
                }
                else
                {
                    leaner = learnerResponse.Learner;
                }

                if (leaner == null)
                {
                    this.failoverService.LogFailedRequest();
                }

            }

            // Return the learner object (which may be null if not found) 
            // this could instead be a thrown expception, depending on how this class library is intended to be used.
            return leaner;

        }
    }
}
