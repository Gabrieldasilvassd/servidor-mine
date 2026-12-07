//
// Source code recreated from a .class file by IntelliJ IDEA
// (powered by FernFlower decompiler)
//

package io.ncbpfluffybear.fluffymachines.objects;

import io.github.thebusybiscuit.slimefun4.api.items.ItemGroup;
import io.github.thebusybiscuit.slimefun4.api.items.SlimefunItem;
import io.github.thebusybiscuit.slimefun4.api.items.SlimefunItemStack;
import io.github.thebusybiscuit.slimefun4.api.recipes.RecipeType;
import io.github.thebusybiscuit.slimefun4.core.attributes.NotHopperable;
import org.bukkit.inventory.ItemStack;

/**
 * Bloques cuyo material vanilla tiene inventario propio (BARREL, SMOKER, COMPOSTER,
 * BLAST_FURNACE). El @EventHandler que habia aqui nunca se registraba (un SlimefunItem
 * no es Listener), asi que las tolvas metian items en el contenedor vanilla oculto y
 * desaparecian. NotHopperable hace que el HopperListener del nucleo cancele la tolva.
 */
public class NonHopperableBlock extends SlimefunItem implements NotHopperable {
    public NonHopperableBlock(ItemGroup category, SlimefunItemStack item, RecipeType recipeType, ItemStack[] recipe) {
        super(category, item, recipeType, recipe);
    }
}
