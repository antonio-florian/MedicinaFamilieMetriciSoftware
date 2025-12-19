using System.Collections.Generic;
using MedicinaFamilieMetrici.Models;

namespace MedicinaFamilieMetrici.Models.Iterator
{
    // exemplu simplu de iterator (pattern) peste lista de Pacient
    public class PacientIterator
    {
        private readonly IList<Pacient> _pacienti;
        private int _position = -1;

        public PacientIterator(IList<Pacient> pacienti)
        {
            _pacienti = pacienti ?? new List<Pacient>();
        }

        public bool HasNext()
        {
            return _position + 1 < _pacienti.Count;
        }

        public Pacient? Next()
        {
            if (!HasNext()) return null;
            _position++;
            return _pacienti[_position];
        }

        public void Reset() => _position = -1;
    }
}