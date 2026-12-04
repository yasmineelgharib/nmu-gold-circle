using System;
using System.Collections.Generic;
using SmartGameyaWinForms.Models;

namespace SmartGameyaWinForms.DataStructures
{
    public class MemberLookupDirectory
    {
        private readonly Dictionary<int, Member> _byId = new Dictionary<int, Member>();
        private readonly Dictionary<string, Member> _byPhone = new Dictionary<string, Member>(StringComparer.OrdinalIgnoreCase);

        public int Count => _byId.Count;

        public void AddOrUpdate(Member member)
        {
            _byId[member.MemberId] = member;
            string cleanPhone = NormalizePhone(member.PhoneNumber);
            if (!string.IsNullOrEmpty(cleanPhone))
            {
                _byPhone[cleanPhone] = member;
            }
        }

        public bool Remove(int memberId)
        {
            if (!_byId.TryGetValue(memberId, out var member)) return false;

            _byId.Remove(memberId);
            string cleanPhone = NormalizePhone(member.PhoneNumber);
            _byPhone.Remove(cleanPhone);
            return true;
        }

        public Member? FindById(int memberId)
        {
            _byId.TryGetValue(memberId, out var member);
            return member;
        }

        public Member? FindByPhone(string phoneNumber)
        {
            string cleanPhone = NormalizePhone(phoneNumber);
            _byPhone.TryGetValue(cleanPhone, out var member);
            return member;
        }

        public Member? InstantLookup(string query)
        {
            if (string.IsNullOrWhiteSpace(query)) return null;
            string trimmed = query.Trim();

            if (int.TryParse(trimmed, out int id))
            {
                var byId = FindById(id);
                if (byId != null) return byId;
            }

            return FindByPhone(trimmed);
        }

        private static string NormalizePhone(string phone)
        {
            return phone.Replace(" ", "").Replace("-", "").Trim();
        }
    }
}
