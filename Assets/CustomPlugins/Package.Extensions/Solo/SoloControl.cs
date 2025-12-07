using System;
using CustomPlugins.Package.Extensions.Solo.Services;

namespace CustomPlugins.Package.Extensions.Solo
{
    public struct SoloControl : IDisposable
    {
        public SoloControl(SoloThread mSoloThread)
        {
            m_soloThread = mSoloThread;
            m_soloThread.SetBusy();
        }

        private SoloThread m_soloThread;

        public void Dispose()
        {
            m_soloThread.SetPending();
        }
    }
}