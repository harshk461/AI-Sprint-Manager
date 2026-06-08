const KEY = "ai_sprint_selected_project";

export function getSelectedProjectId() {
  return localStorage.getItem(KEY);
}

export function setSelectedProjectId(id: string) {
  localStorage.setItem(KEY, id);
}
