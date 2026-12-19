using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ncfe.CodeTest
{
    public class FailoverService : IFailoverService
    {
        private static bool IsFailoverModeEnabled()
        {
            bool isFailoverModeEnabled = false;
            bool.TryParse(ConfigurationManager.AppSettings["IsFailoverModeEnabled"], out isFailoverModeEnabled);
            return isFailoverModeEnabled;
        }

        public void LogFailedRequest()
        {
            //log failed request to database

        }

        public bool ShouldUseFailoverDataAccess()
        {
            if(IsFailoverModeEnabled())
            {
                var failedRequests = 0;
                var failoverRespository = new FailoverRepository();
                var failoverEntries = failoverRespository.GetFailOverEntries();
                foreach (var failoverEntry in failoverEntries)
                {
                    if (failoverEntry.DateTime > DateTime.Now.AddMinutes(-10))
                    {
                        failedRequests++;
                        if(failedRequests > 100)
                        {
                            return true;
                        }
                    }
                }
            }
            return false;
        }

        public LearnerResponse GetLearnerById(int learnerId)
        {
            return FailoverLearnerDataAccess.GetLearnerById(learnerId);
        }
    }
}
