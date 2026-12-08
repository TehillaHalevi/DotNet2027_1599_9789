
namespace BO.Exceptions
{
    [Serializable]
    class Exceptions
    {
        [Serializable]
        public class BlExistsIDException : Exception
        {
            public BlExistsIDException(string? message) : base(message) { }
            public BlExistsIDException(string message, Exception innerException) : base(message, innerException) { }
        }

        [Serializable]
        public class BlNotExistException : Exception
        {
            public BlNotExistException(string? message) : base(message) { }
            public BlNotExistException(string message, Exception innerException) : base(message, innerException) { }
        }

        [Serializable]
        public class BlInvalidInputException : Exception
        {
            public BlInvalidInputException(string? message) : base(message) { }
            public BlInvalidInputException(string message, Exception innerException) : base(message, innerException) { }
        }
        public class BlInvalidCorrectAnsCountException : Exception
        {
            public BlInvalidCorrectAnsCountException(string? message) : base(message) { }
            public BlInvalidCorrectAnsCountException(string message, Exception innerException) : base(message, innerException) { }
        }
    }
}
