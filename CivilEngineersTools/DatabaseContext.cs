using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CivilEngineersTools.Model;

namespace CivilEngineersTools
{
    public static class DatabaseContext
    {
        private static CivilEngineersToolsEntities _context;
        private static Пользователь _currentUser;

        public static CivilEngineersToolsEntities GetContext()
        {
            if (_context == null)
            {
                _context = new CivilEngineersToolsEntities();
            }
            return _context;
        }

        public static void SetCurrentUser(Пользователь user)
        {
            _currentUser = user;
        }

        public static Пользователь GetCurrentUser()
        {
            return _currentUser;
        }

        public static void DisposeContext()
        {
            if (_context != null)
            {
                _context.Dispose();
                _context = null;
            }
        }
    }
}