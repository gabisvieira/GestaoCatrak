using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using GestaoCatrak.Data;
using GestaoCatrak.Models;

namespace GestaoCatrak.Controllers
{
    public class AcessoLogsController : Controller
    {
        private readonly AppDbContext _context;

        public AcessoLogsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: AcessoLogs
        public async Task<IActionResult> Index()
        {
            var appDbContext = _context.AcessoLog.Include(a => a.Aluno);
            return View(await appDbContext.ToListAsync());
        }


        // GET: AcessoLogs/Create
        public IActionResult Create()
        {
            ViewData["AlunoId"] = new SelectList(_context.Alunos, "Id", "Id");
            return View();
        }

        // POST: AcessoLogs/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,AlunoId,Data,Entrada,Saida,Atrasado")] AcessoLog acessoLog)
        {
            if (ModelState.IsValid)
            {
                _context.Add(acessoLog);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["AlunoId"] = new SelectList(_context.Alunos, "Id", "Id", acessoLog.AlunoId);
            return View(acessoLog);
        }

        // GET: AcessoLogs/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var acessoLog = await _context.AcessoLog.FindAsync(id);
            if (acessoLog == null)
            {
                return NotFound();
            }
            ViewData["AlunoId"] = new SelectList(_context.Alunos, "Id", "Id", acessoLog.AlunoId);
            return View(acessoLog);
        }

        // POST: AcessoLogs/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,AlunoId,Data,Entrada,Saida,Atrasado")] AcessoLog acessoLog)
        {
            if (id != acessoLog.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(acessoLog);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!AcessoLogExists(acessoLog.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["AlunoId"] = new SelectList(_context.Alunos, "Id", "Id", acessoLog.AlunoId);
            return View(acessoLog);
        }

        // GET: AcessoLogs/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var acessoLog = await _context.AcessoLog
                .Include(a => a.Aluno)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (acessoLog == null)
            {
                return NotFound();
            }

            return View(acessoLog);
        }

        // POST: AcessoLogs/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var acessoLog = await _context.AcessoLog.FindAsync(id);
            if (acessoLog != null)
            {
                _context.AcessoLog.Remove(acessoLog);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool AcessoLogExists(int id)
        {
            return _context.AcessoLog.Any(e => e.Id == id);
        }
    }
}
