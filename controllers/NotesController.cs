using Microsoft.AspNetCore.Mvc;
using MiniNotes.Models;

namespace MiniNotes.controllers;

[ApiController]
[Route("notes")]

public class NotesController : ControllerBase
{


    private static List<Note> notes =
[
    new Note
    {
        Id = 0,
        Name = "My first note",
        Created = DateTime.UtcNow
    }
];

    [HttpGet]
    public IActionResult GetAll()
    {
        return Ok(notes);
    }

    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var note = notes.FirstOrDefault(n => n.Id == id);

        if (note == null)
            return NotFound();

        return Ok(note);
    }


    [HttpPost]
    public IActionResult Create([FromBody] string noteText)
    {
        if (string.IsNullOrWhiteSpace(noteText))
        {
            return BadRequest("Note text is required");
        }

        Note localNote = new()
        {
            Id = GetLastIndex(),
            Name = noteText,
            Created = DateTime.UtcNow

        };
        notes.Add(localNote);

        return Ok(localNote);
    }

    [HttpDelete("{index}")]
    public IActionResult Delete(int index)
    {

        var note = notes.FirstOrDefault(n => n.Id == index);
        if (note == null)
        {
            return NotFound($"Note with id {index} not found");
        }
        notes.Remove(note);
        return Ok("Note has been deleted");


    }





    [HttpPatch("{index}")]
    public IActionResult Edit(int index, [FromBody] String message)
    {
        for (int i = 0; i < notes.Count; i++)
        {
            if (notes[i].Id == index)
            {
                notes[i] = new()
                {
                    Id = notes[i].Id,
                    Name = message,
                    Created = notes[i].Created
                };
                return Ok(notes[i]);
            }
        }
        return NotFound($"Note with id {index} not found");
    }




    private static int GetLastIndex()
    {
        if (notes.Count <= 0)
        {
            return 0;
        }
        else
        {
            return notes.Count;
        }



    }
}