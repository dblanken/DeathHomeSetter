# Death Home Setter

A Vintage Story mod that automatically saves your death location as a home point, allowing you to quickly teleport back to your corpse.

## Features

- Automatically sets a home named "death" when you die
- Works seamlessly with MultiHomeTP's `/home` command
- Use `/home death` to teleport back to your last death location
- Each death updates the "death" home to your new death location

## Requirements

- Vintage Story 1.21.6+
- [MultiHomeTP](https://mods.vintagestory.at/mutihometp) (required dependency)
- [PlayerCorpse](https://mods.vintagestory.at/playercorpse) (recommended, for corpse retrieval)

## Installation

1. Download the latest release zip
2. Place the zip file in your Vintage Story `Mods` folder
3. Ensure MultiHomeTP is also installed

## Usage

1. Die (hopefully not on purpose)
2. You'll see a message: "Your death location has been saved. Use /home death to return."
3. Use `/home death` to teleport back to your corpse
4. Retrieve your items from your corpse

## Building from Source

```bash
./build.sh
```

The release zip will be created in the `Releases` folder.

## License

MIT
