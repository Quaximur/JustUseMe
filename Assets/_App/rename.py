
import os
import sys

TEXT_EXTENSIONS = {
    ".asset", ".asmdef", ".json", ".meta",
    ".cs", ".txt", ".xml", ".yaml", ".yml",
    ".uss", ".uxml", ".prefab"
}

def rename_recursive(root_dir, old_text, new_text):
    for current_dir, dirs, files in os.walk(root_dir, topdown=False):

        for filename in files:
            file_path = os.path.join(current_dir, filename)
            extension = os.path.splitext(filename)[1].lower()

            if extension in TEXT_EXTENSIONS:
                try:
                    with open(file_path, "r", encoding="utf-8") as file:
                        content = file.read()

                    if old_text in content:
                        new_content = content.replace(old_text, new_text)

                        with open(file_path, "w", encoding="utf-8") as file:
                            file.write(new_content)

                        print(f"Content: {file_path}")

                except (UnicodeDecodeError, PermissionError, OSError):
                    pass

        for filename in files:
            if old_text in filename:
                old_path = os.path.join(current_dir, filename)
                new_filename = filename.replace(old_text, new_text)
                new_path = os.path.join(current_dir, new_filename)

                if os.path.exists(new_path):
                    print(f"Skipped (already exists): {new_path}")
                    continue

                os.rename(old_path, new_path)
                print(f"File: {old_path} -> {new_path}")

        for dirname in dirs:
            if old_text in dirname:
                old_path = os.path.join(current_dir, dirname)
                new_dirname = dirname.replace(old_text, new_text)
                new_path = os.path.join(current_dir, new_dirname)

                if os.path.exists(new_path):
                    print(f"Skipped (already exists): {new_path}")
                    continue

                os.rename(old_path, new_path)
                print(f"Directory: {old_path} -> {new_path}")


if __name__ == "__main__":
    if len(sys.argv) != 3:
        print("Usage: python rename.py <old_text> <new_text>")
        sys.exit(1)

    old_text = sys.argv[1]
    new_text = sys.argv[2]

    if not old_text:
        print("Error: old_text cannot be empty")
        sys.exit(1)

    rename_recursive(os.getcwd(), old_text, new_text)
    print("Done!")
