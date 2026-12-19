namespace Ncfe.CodeTest
{
    public interface IFailoverService
    {
        void LogFailedRequest();
        bool ShouldUseFailoverDataAccess();
        LearnerResponse GetLearnerById(int learnerId);
    }
}
