
export function JsonPrettify(json: string | null) : string {
    if (json === null || json === "") {
        return '';
    }
    try {
        return JSON.stringify(JSON.parse(json), null, 4);
    } catch (e) {
        return json;
    }
}