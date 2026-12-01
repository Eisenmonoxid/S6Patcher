local ExpectedHeader = string.char(27, 76, 117, 97, 81, 0, 1, 4, 4, 4, 8, 0)
assert(_VERSION == "Lua 5.1", "Lua 5.1 is required to compile the game scripts")

local Scripts = {
	{
		SourcePath = "Resources/Scripts/MainMenuUserScript.lua",
		OutputPath = "Resources/Scripts/EMXBinData.s6patcher",
		ChunkName = "EMXBinData.s6patcher"
	},
	{
		SourcePath = "Resources/Scripts/UserScriptGlobalRaw.lua",
		OutputPath = "Resources/Scripts/UserScriptGlobal.lua",
		ChunkName = "UserScriptGlobal.lua"
	},
	{
		SourcePath = "Resources/Scripts/UserScriptLocalRaw.lua",
		OutputPath = "Resources/Scripts/UserScriptLocal.lua",
		ChunkName = "UserScriptLocal.lua"
	}
}

for _, Script in ipairs(Scripts) do
	local SourceFile = assert(io.open(Script.SourcePath, "rb"))
	local Source, ReadError = SourceFile:read("*a")
	assert(Source, ReadError)
	assert(SourceFile:close())

	local Chunk, Error = loadstring(Source, "@" .. Script.ChunkName)
	assert(Chunk, Error)

	local Bytecode = string.dump(Chunk)
	assert(
		string.sub(Bytecode, 1, #ExpectedHeader) == ExpectedHeader,
		"32-bit Lua 5.1 is required to compile " .. Script.OutputPath
	)

	local OutputFile = assert(io.open(Script.OutputPath, "wb"))
	assert(OutputFile:write(Bytecode))
	assert(OutputFile:close())
end
