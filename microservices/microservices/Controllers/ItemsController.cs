using System;
using Microsoft.AspNetCore.Mvc;
using static microservices.Dtos;
using System.Collections.Generic;
using System.Threading.Tasks;
using microservices.Entities;
using Play.Common;


namespace microservices.Controllers
{

    [ApiController]
    [Route("items")]
    public class ItemsController : ControllerBase
    {
        private readonly IRepository<Item> itemsRepository;

        public ItemsController(IRepository<Item> itemsRepository)
        {
            this.itemsRepository = itemsRepository;
        }

        [HttpGet]
        public async Task <IEnumerable<ItemDto>> GetAsync()
        {
            var items = (await itemsRepository.GetAllAsync())
                        .Select(item => item.AsDto());
            return items;
        }

        //GET/items/{id}
        [HttpGet("{id}", Name = "GetItem")]
        public async Task <ActionResult <ItemDto>> GetByIdAsync(Guid id)
        {
            var item = await itemsRepository.GetAsync(id);

            if (item == null)
            {
                return NotFound();
            }
            return item.AsDto();
        } 


        //POST/items
        // POST/items
        [HttpPost]
        public async Task<ActionResult<ItemDto>> PostAsync(CreateItemDto createItemDto)
        {
            var item = new Item
            {
                Name = createItemDto.Name,
                Description = createItemDto.Description,
                Price = createItemDto.Price,
                CreatedDate = DateTimeOffset.UtcNow,
            };
            await itemsRepository.CreateAsync(item);
    
            // MÓDOSÍTÁS ITT: CreatedAtRoute használata a Controller/Action nevek helyett
            var itemDto = item.AsDto();

            return CreatedAtRoute("GetItem", new { id = itemDto.Id }, itemDto);
        //                     ^ Route név            ^ Paraméterek       ^ Válasz törzse
        }


        //PUT/items/{id}
        [HttpPut("{id}")]
        public async Task <IActionResult> PutAsync(Guid id, UpdateItemDto updateItemDto)
        {
            var existingItem = await itemsRepository.GetAsync(id);
            if (existingItem == null)
            {
                return NotFound();
            }

            existingItem.Name = updateItemDto.Name;
            existingItem.Description = updateItemDto.Description;
            existingItem.Price = updateItemDto.Price;

            await itemsRepository.UpdateAsync(existingItem);

            return NoContent();
        }

        //DELETE/items/{id}
        [HttpDelete("{id}")]
        public async Task <IActionResult> DeleteAsync(Guid id)
        {
            var item = await itemsRepository.GetAsync(id);

            if (item == null)
            {
                return NotFound();
            }

            await itemsRepository.RemoveAsync(item.Id);

            return NoContent();
        }
    }
}