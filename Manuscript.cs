using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab9
{
    public class Manuscript : IApprove
    {
        private bool approvedByAuthor = false;
        private bool approvedByEditor = false;


        public event Action ReadyForPublishing;
        public event Action ReviewFailed;
        public Action PublicationActions;


        public void ApproveAuthor()
        {
            approvedByAuthor = true;
            CheckState();
        }

        public void ApproveEditor()
        {
            approvedByEditor = true;
            CheckState();
        }

        public void Reject(string reason = null)
        {
            approvedByAuthor = false;
            approvedByEditor = false;
            ReviewFailed?.Invoke();
        }

        private void CheckState()
        {
            if (approvedByAuthor && approvedByEditor)
            {
                ReadyForPublishing?.Invoke();
                PublicationActions?.Invoke();
            }
        }
    }
}
