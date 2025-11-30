using System.Text.Json.Serialization;

namespace MinTodo.Api.Models
{
    /// <summary>
    /// Representerer et enkelt gjøremål (todo item) i applikasjonen.
    /// Entiteten brukes av EF Core og som DTO i API-responsene.
    /// </summary>
    public class TodoItem
    {
        /// <summary>
        /// Primærnøkkelen for TodoItem. EF Core bruker dette som PK (primærnøkkel)og autogenererer verdier.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Tittelen eller beskrivelsen av gjøremålet. Denne er påkrevd (ikke-null).
        /// </summary>
        public string Title { get; set; } = string.Empty;

        /// <summary>
        /// Angir om oppgaven er fullført (true) eller ikke (false).
        /// </summary>
        public bool IsCompleted { get; set; }

        public int UserId {get; set;} //kobling mellom bruker og todoitem.

        [JsonIgnore]
        public User? User {get; set;} //navigasjons-egenskap til bruker.

        // Det vil si at vi skaper en til mange relasjnen, en bruker kan ha mange todoitems. og hver todoitem tilhører en bruker.
    }
}