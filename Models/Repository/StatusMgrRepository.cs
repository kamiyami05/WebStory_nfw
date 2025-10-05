using System;
using System.Collections.Generic;
using System.Linq;
using web_classicô.Models.Entities;
using web_classicô.Models.ModelViews;

namespace web_classicô.Models.Repository
{
    public class StatusMgrRepository
    {
        private readonly web_storyEntities _context;

        public StatusMgrRepository()
        {
            _context = new web_storyEntities();
        }

        public void add(Status status)
        {
            if (status == null)
                throw new ArgumentNullException(nameof(status));

            var dbStatus = new tbl_status
            {
                C_title = status.title,
                C_active = status.active,
                C_group_status_id = status.group_status_id
            };

            _context.tbl_status.Add(dbStatus);
            _context.SaveChanges();
        }

        public void update(Status status)
        {
            if (status == null)
                throw new ArgumentNullException(nameof(status));

            var dbStatus = _context.tbl_status.Find(status.id);
            if (dbStatus != null)
            {
                dbStatus.C_title = status.title;
                dbStatus.C_active = status.active;
                dbStatus.C_group_status_id = status.group_status_id;
                _context.SaveChanges();
            }
        }

        public void delete(int id)
        {
            var dbStatus = _context.tbl_status.Find(id);
            if (dbStatus != null)
            {
                _context.tbl_status.Remove(dbStatus);
                _context.SaveChanges();
            }
        }

        public List<Status> getAll()
        {
            var statuses = _context.tbl_status.Select(c => new Status
            {
                id = c.C_id,
                title = c.C_title,
                active = c.C_active.HasValue ? c.C_active.Value : 0,
                group_status_id = c.C_group_status_id.HasValue ? c.C_group_status_id.Value : 0
            }).ToList();

            return statuses;
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}